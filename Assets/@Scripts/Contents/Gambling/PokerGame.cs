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

    public IReadOnlyList<PokerSeat> Seats => _seats;
    public long Pot => _pot;

    public PokerSeat PlayerSeat => _seats.Find(s => s.IsHumanPlayer);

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

        foreach (var s in _seats) s.Reset();

        // 1) 딜러 오른쪽부터 반시계방향으로 4장씩
        for (int i = 0; i < POKER_INITIAL_DEAL_COUNT; i++)
            foreach (var s in _seats)
                s.Hand.Add(_deck.Draw());

        // 2) 1장 버리고 1장 오픈 (NPC는 랜덤)
        foreach (var s in _seats)
            s.AutoDiscardAndOpen();

        State = EGamblingState.Betting;
    }

    public void OnUpdate() { /* 입력 또는 AI 베팅 트리거는 외부에서 호출 */ }

    public void OnExit() { State = EGamblingState.Closed; }

    /// <summary>플레이어 입력 → 베팅 진행.</summary>
    public void SubmitPlayerAction(EBettingAction action)
    {
        if (State != EGamblingState.Betting) return;
        if (_seats[_currentSeatIndex].IsHumanPlayer == false) return;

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

        // NPC 차례면 자동 결정
        var current = _seats[_currentSeatIndex];
        if (current.IsHumanPlayer == false)
            ProcessAITurn(current);
    }

    void ProcessAITurn(PokerSeat seat)
    {
        var rank = PokerHandEvaluator.Evaluate(seat.Hand);
        var cat  = PokerHandEvaluator.GetCategory(rank);
        bool potHigh = _pot >= seat.StartMoney / 2;

        var decision = PokerBettingTable.Decide(seat.Hand.Count, potHigh, cat, _lastAction == EBettingAction.Half);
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

        PokerSeat winner = null;
        EPokerHand bestRank = EPokerHand.None;
        foreach (var s in _seats)
        {
            if (s.IsFolded) continue;
            var r = PokerHandEvaluator.Evaluate(s.Hand);
            if (r > bestRank)
            {
                bestRank = r;
                winner = s;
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
