using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static Define;

// 도박장 플레이 화면. 5좌석 동적 표시 + 카드 인스턴싱 + 의심도 색상 + NPC 디시전 인디케이터.
public class UI_GamblingPopup : UI_Popup
{
    enum GameObjects
    {
        ContentObject,
        Seat0_Container, Seat1_Container, Seat2_Container, Seat3_Container, Seat4_Container,
        SuspicionDot1, SuspicionDot2, SuspicionDot3,
        ThinkingIndicator,
        BettingPanel,
    }

    enum Buttons
    {
        CallButton,
        HalfButton,
        DieButton,
        AllInButton,
        ExitButton,
    }

    enum Texts
    {
        PotText,
        HandRankText,
        Seat0_Name, Seat1_Name, Seat2_Name, Seat3_Name, Seat4_Name,
        Seat0_Money, Seat1_Money, Seat2_Money, Seat3_Money, Seat4_Money,
        Seat0_Action, Seat1_Action, Seat2_Action, Seat3_Action, Seat4_Action,
    }

    const int SEAT_COUNT = 5;
    Transform[] _handContainers = new Transform[SEAT_COUNT];
    List<GameObject>[] _spawnedCards = new List<GameObject>[SEAT_COUNT];

    public override bool Init()
    {
        if (base.Init() == false) return false;

        BindObjects(typeof(GameObjects));
        BindButtons(typeof(Buttons));
        BindTexts(typeof(Texts));

        for (int i = 0; i < SEAT_COUNT; i++)
        {
            var seatRoot = GetObject((int)GameObjects.Seat0_Container + i);
            _handContainers[i] = seatRoot != null ? Util.FindChild(seatRoot, "HandContainer", true)?.transform : null;
            _spawnedCards[i] = new List<GameObject>();
        }

        GetButton((int)Buttons.CallButton).gameObject.BindEvent(_ => OnBet(EBettingAction.Call));
        GetButton((int)Buttons.HalfButton).gameObject.BindEvent(_ => OnBet(EBettingAction.Half));
        GetButton((int)Buttons.DieButton).gameObject.BindEvent(_ => OnBet(EBettingAction.Die));
        GetButton((int)Buttons.AllInButton).gameObject.BindEvent(_ => OnBet(EBettingAction.AllIn));
        GetButton((int)Buttons.ExitButton).gameObject.BindEvent(_ => OnClickExit());

        Managers.Event.AddEvent(EEventType.GamblingStateChanged, Refresh);
        Refresh();
        return true;
    }

    void Update()
    {
        // NPC 디시전 인디케이터 + 베팅 버튼 활성/비활성은 매 프레임 토글
        if (Managers.Gambling?.CurrentGame is PokerGame poker)
        {
            var indicator = GetObject((int)GameObjects.ThinkingIndicator);
            if (indicator != null) indicator.SetActive(poker.IsAIThinking);

            UpdateBettingButtons(poker);
        }
    }

    void Refresh()
    {
        if (Managers.Gambling?.CurrentGame is PokerGame poker)
        {
            UpdateSuspicion(Managers.Game.Suspicion);

            for (int i = 0; i < SEAT_COUNT; i++)
            {
                var seat = i < poker.Seats.Count ? poker.Seats[i] : null;
                UpdateSeat(i, seat);
            }

            GetText((int)Texts.PotText).text = $"POT: ${poker.Pot:N0}";

            var pSeat = poker.PlayerSeat;
            var rankText = GetText((int)Texts.HandRankText);
            if (pSeat != null && rankText != null)
            {
                var rank = PokerHandEvaluator.Evaluate(pSeat.Hand);
                rankText.text = $"HAND: {rank}";
            }
        }
    }

    void UpdateSuspicion(int level)
    {
        SetDotColor((int)GameObjects.SuspicionDot1, level >= 1 ? Color.yellow : Color.gray);
        SetDotColor((int)GameObjects.SuspicionDot2, level >= 2 ? Color.red    : Color.gray);
        SetDotColor((int)GameObjects.SuspicionDot3, level >= 3 ? Color.red    : Color.gray);
    }

    void SetDotColor(int objIdx, Color c)
    {
        var go = GetObject(objIdx);
        if (go == null) return;
        var img = go.GetComponent<Image>();
        if (img != null) img.color = c;
    }

    void UpdateSeat(int seatIdx, PokerSeat seat)
    {
        var container = GetObject((int)GameObjects.Seat0_Container + seatIdx);
        if (container == null) return;

        container.SetActive(seat != null);
        if (seat == null) { ClearCards(seatIdx); return; }

        string nm = seat.IsHumanPlayer ? "Player" : $"NPC{seatIdx}";
        if (seat.IsFolded) nm += " (Fold)";

        var nameText   = GetText((int)Texts.Seat0_Name + seatIdx);
        var moneyText  = GetText((int)Texts.Seat0_Money + seatIdx);
        var actionText = GetText((int)Texts.Seat0_Action + seatIdx);

        if (nameText != null)   nameText.text   = nm;
        if (moneyText != null)  moneyText.text  = $"${seat.Money:N0}";
        if (actionText != null) actionText.text = seat.LastAction == EBettingAction.None ? "" : seat.LastAction.ToString();

        ClearCards(seatIdx);
        var handContainer = _handContainers[seatIdx];
        if (handContainer == null) return;

        for (int c = 0; c < seat.Hand.Count; c++)
        {
            var card = seat.Hand[c];
            bool faceUp = seat.IsHumanPlayer || card.IsOpen;

            var go = Managers.Resource.Instantiate("UI_CardItem", handContainer);
            if (go == null) continue;
            var item = go.GetOrAddComponent<UI_CardItem>();
            item.SetCard(card, faceUp);
            _spawnedCards[seatIdx].Add(go);
        }
    }

    void ClearCards(int seatIdx)
    {
        if (_spawnedCards[seatIdx] == null) return;
        foreach (var go in _spawnedCards[seatIdx])
            Managers.Resource.Destroy(go);
        _spawnedCards[seatIdx].Clear();
    }

    void UpdateBettingButtons(PokerGame poker)
    {
        bool myTurn = poker.IsPlayerTurn;
        SetBtnActive(Buttons.CallButton,  myTurn && poker.IsActionAllowed(EBettingAction.Call));
        SetBtnActive(Buttons.HalfButton,  myTurn && poker.IsActionAllowed(EBettingAction.Half));
        SetBtnActive(Buttons.DieButton,   myTurn && poker.IsActionAllowed(EBettingAction.Die));
        SetBtnActive(Buttons.AllInButton, myTurn && poker.IsActionAllowed(EBettingAction.AllIn));
    }

    void SetBtnActive(Buttons btn, bool active)
    {
        var b = GetButton((int)btn);
        if (b != null) b.interactable = active;
    }

    void OnBet(EBettingAction action)
    {
        if (Managers.Gambling.CurrentGame is PokerGame poker)
        {
            poker.SubmitPlayerAction(action);
            Refresh();
        }
    }

    void OnClickExit()
    {
        Managers.Gambling.EndGame();
        ClosePopupUI();
    }

    void OnDestroy()
    {
        if (Managers.Event != null)
            Managers.Event.RemoveEvent(EEventType.GamblingStateChanged, Refresh);
    }
}
