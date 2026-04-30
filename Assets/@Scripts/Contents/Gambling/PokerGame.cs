using System.Collections.Generic;
using UnityEngine;
using static Define;

/// <summary>
/// 포커 게임 인스턴스. 기획서 포커 순서(딜·디스카드·베팅·반복·쇼다운)를 상태기로 표현.
/// </summary>
public class PokerGame : IGamblingGame
{
    public EGamblingState State { get; private set; }

    Deck _deck = new Deck();
    List<PokerSeat> _seats = new List<PokerSeat>();
    long _pot;
    int _currentSeatIndex;
    int _bettingRound;
    EBettingAction _lastAction = EBettingAction.None;

    // 기획서 §3.11 #5: NPC 결정 최소 0.5초 대기 (UI에 "계산 중" 인디케이터 표시용).
    PokerSeat _pendingAISeat;
    float _aiThinkTimer;
    public bool IsAIThinking => _pendingAISeat != null;

    public IReadOnlyList<PokerSeat> Seats => _seats;
    public long Pot => _pot;
    public int  BettingRound => _bettingRound;
    public int  CurrentSeatIndex => _currentSeatIndex;

    public PokerSeat PlayerSeat => _seats.Find(s => s.IsHumanPlayer);
    public PokerSeat CurrentSeat => _seats.Count > 0 ? _seats[_currentSeatIndex] : null;
    public bool      IsPlayerTurn => State == EGamblingState.Betting && CurrentSeat != null && CurrentSeat.IsHumanPlayer && !IsAIThinking;

    // 기획서 §5.3 #5: 처음 겜블러 기준 2바퀴 전엔 더블/하프 가능, 2바퀴 뒤엔 콜/다이만.
    public bool IsActionAllowed(EBettingAction action)
    {
        if (_bettingRound >= 2)
            return action == EBettingAction.Call || action == EBettingAction.Die;
        return true;
    }

    public void Setup(IList<PokerSeat> seats)
    {
        _seats.Clear();
        _seats.AddRange(seats);
    }

    public void OnEnter()
    {
        _deck.Reset();
        _deck.Shuffle();
        _pot = 0;
        _bettingRound = 0;
        _currentSeatIndex = 0;
        _lastAction = EBettingAction.None;
        _pendingAISeat = null;
        _aiThinkTimer = 0f;

        foreach (var s in _seats) s.Reset();

        // 1) 딜러 오른쪽부터 반시계방향으로 4장씩
        for (int i = 0; i < POKER_INITIAL_DEAL_COUNT; i++)
            foreach (var s in _seats)
                s.Hand.Add(_deck.Draw());

        // 2) 1장 버리고 1장 오픈 (NPC는 랜덤)
        foreach (var s in _seats)
            s.AutoDiscardAndOpen();

        State = EGamblingState.Betting;

        // 첫 좌석이 NPC면 디시전 텀 시작
        var first = _seats[_currentSeatIndex];
        if (first.IsHumanPlayer == false)
            ScheduleAITurn(first);
    }

    public void OnUpdate()
    {
        if (_pendingAISeat == null) return;
        // 팝업 열렸을 때 timeScale=0이라 unscaledDeltaTime 사용
        _aiThinkTimer += Time.unscaledDeltaTime;
        if (_aiThinkTimer < MIN_DECISION_TIME) return;

        var seat = _pendingAISeat;
        _pendingAISeat = null;
        _aiThinkTimer = 0f;
        ProcessAITurn(seat);
    }

    public void OnExit()
    {
        State = EGamblingState.Closed;
        _pendingAISeat = null;
    }

    /// <summary>플레이어 입력 → 베팅 진행.</summary>
    public void SubmitPlayerAction(EBettingAction action)
    {
        if (State != EGamblingState.Betting) return;
        if (_seats[_currentSeatIndex].IsHumanPlayer == false) return;
        if (!IsActionAllowed(action)) return; // 후반 라운드에 더블/하프/올인 입력은 무시 (UI에서 비활성 권장)

        ApplyAction(_seats[_currentSeatIndex], action);
        AdvanceTurn();
    }

    void ApplyAction(PokerSeat seat, EBettingAction action)
    {
        seat.LastAction = action;
        _lastAction = action;

        switch (action)
        {
            case EBettingAction.Call:
                seat.PaidThisRound += seat.MinCall;
                _pot += seat.MinCall;
                break;
            case EBettingAction.Half:
                long half = (_pot / 2) + 1;
                seat.PaidThisRound += half;
                _pot += half;
                break;
            case EBettingAction.AllIn:
                _pot += seat.Money;
                seat.PaidThisRound += seat.Money;
                seat.Money = 0;
                break;
            case EBettingAction.Die:
                seat.IsFolded = true;
                break;
        }
    }

    void AdvanceTurn()
    {
        // 다음 좌석으로 이동 + 라운드 종료 판정
        do { _currentSeatIndex = (_currentSeatIndex + 1) % _seats.Count; }
        while (_seats[_currentSeatIndex].IsFolded);

        if (_currentSeatIndex == 0)
        {
            _bettingRound++;
            if (_bettingRound >= 5 || RemainingPlayers() <= 1)
            {
                Showdown();
                return;
            }

            // 다음 카드 분배 (기획서 포커 순서 6번)
            foreach (var s in _seats)
                if (s.IsFolded == false) s.Hand.Add(_deck.Draw());
        }

        // NPC 차례면 디시전 텀 후 자동 결정
        var current = _seats[_currentSeatIndex];
        if (current.IsHumanPlayer == false)
            ScheduleAITurn(current);
    }

    void ScheduleAITurn(PokerSeat seat)
    {
        _pendingAISeat = seat;
        _aiThinkTimer = 0f;
        Managers.Event.Raise(EEventType.GamblingStateChanged); // UI에 "계산 중" 표시 트리거
    }

    void ProcessAITurn(PokerSeat seat)
    {
        var rank = PokerHandEvaluator.Evaluate(seat.Hand);
        var cat  = PokerHandEvaluator.GetCategory(rank);
        bool potHigh = _pot >= seat.StartMoney / 2;

        var decision = PokerBettingTable.Decide(seat.Hand.Count, potHigh, cat, _lastAction == EBettingAction.Half);

        // 후반 라운드(2바퀴↑)에는 콜/다이만 허용 → 표 결과가 더블/하프/올인이면 폴백
        if (!IsActionAllowed(decision))
            decision = (seat.Money >= seat.MinCall) ? EBettingAction.Call : EBettingAction.Die;

        ApplyAction(seat, decision);
        AdvanceTurn();
    }

    int RemainingPlayers()
    {
        int n = 0;
        foreach (var s in _seats) if (s.IsFolded == false) n++;
        return n;
    }

    void Showdown()
    {
        State = EGamblingState.Showdown;

        // 동률 시 무늬/kicker로 풀이하기 위해 PokerHandResult 비교 사용
        PokerSeat winner = null;
        PokerHandResult bestResult = default;
        bool first = true;
        foreach (var s in _seats)
        {
            if (s.IsFolded) continue;
            var r = PokerHandEvaluator.EvaluateDetailed(s.Hand);
            if (first || r.CompareTo(bestResult) > 0)
            {
                bestResult = r;
                winner = s;
                first = false;
            }
        }

        if (winner != null)
        {
            winner.Money += _pot;
            if (winner.IsHumanPlayer)
                Managers.Game.AddMoney(_pot);
        }

        State = EGamblingState.Settle;
        Managers.Event.Raise(EEventType.GamblingStateChanged);
    }
}

public class PokerSeat
{
    public bool IsHumanPlayer;
    public int  GamblerId;
    public long Money;
    public long StartMoney;
    public long PaidThisRound;
    public long MinCall;
    public bool IsFolded;
    public List<Card> Hand = new List<Card>();
    public EBettingAction LastAction;

    public void Reset()
    {
        Hand.Clear();
        IsFolded = false;
        PaidThisRound = 0;
        StartMoney = Money;
        LastAction = EBettingAction.None;
    }

    public void AutoDiscardAndOpen()
    {
        if (Hand.Count < 4) return;
        // NPC: 1장 버리고 남은 3장 중 1장 오픈 (랜덤)
        int discardIdx = UnityEngine.Random.Range(0, Hand.Count);
        Hand.RemoveAt(discardIdx);

        int openIdx = UnityEngine.Random.Range(0, Hand.Count);
        var c = Hand[openIdx];
        c.IsOpen = true;
        Hand[openIdx] = c;
    }
}
