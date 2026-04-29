using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Define;

/// <summary>
/// 도박장 플레이 화면 UI - 포커/블랙잭 공통 베이스. 카드/베팅/족보/스킬 UI를 노출.
/// </summary>
public class UI_GamblingPopup : UI_Popup
{
    enum GameObjects
    {
        ContentObject,
        PlayerHandContainer,
        OpponentHandContainer,
        BettingPanel,
        SuspicionDot1,
        SuspicionDot2,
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
        PlayerMoneyText,
        OpponentMoneyText,
        PotText,
        CurrentBetText,
        HandRankText,
    }

    public override bool Init()
    {
        if (base.Init() == false) return false;

        BindObjects(typeof(GameObjects));
        BindButtons(typeof(Buttons));
        BindTexts(typeof(Texts));

        GetButton((int)Buttons.CallButton).gameObject.BindEvent(_ => OnBet(EBettingAction.Call));
        GetButton((int)Buttons.HalfButton).gameObject.BindEvent(_ => OnBet(EBettingAction.Half));
        GetButton((int)Buttons.DieButton).gameObject.BindEvent(_ => OnBet(EBettingAction.Die));
        GetButton((int)Buttons.AllInButton).gameObject.BindEvent(_ => OnBet(EBettingAction.AllIn));
        GetButton((int)Buttons.ExitButton).gameObject.BindEvent(_ => OnClickExit());

        Managers.Event.AddEvent(EEventType.GamblingStateChanged, Refresh);
        Refresh();
        return true;
    }

    void Refresh()
    {
        GetText((int)Texts.PlayerMoneyText).text = Util.FormatMoney(Managers.Game.Money);
        // TODO: 카드 컨테이너 갱신, 족보 표시
    }

    void OnBet(EBettingAction action)
    {
        if (Managers.Gambling.CurrentGame is PokerGame poker)
            poker.SubmitPlayerAction(action);
    }

    void OnClickExit()
    {
        Managers.Gambling.EndGame();
        ClosePopupUI();
    }

    void OnDestroy()
    {
        Managers.Event?.RemoveEvent(EEventType.GamblingStateChanged, Refresh);
    }
}
