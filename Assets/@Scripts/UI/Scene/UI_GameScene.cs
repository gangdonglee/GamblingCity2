using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Define;

/// <summary>
/// 인게임 HUD. 기획서 화면 인터페이스 항목 1~12 매핑.
/// </summary>
public class UI_GameScene : UI_Scene
{
    #region enum
    enum GameObjects
    {
        FameGaugeObject,
        ExpGaugeObject,
        MissionAlertObject,
        TeammatePortraitObject,
        PagerIconObject,
    }

    enum Texts
    {
        FameGradeText,
        LevelText,
        MoneyText,
    }

    enum Images
    {
        FameGradeIcon,
        SuspicionDot1,
        SuspicionDot2,
    }

    enum Sliders
    {
        FameSlider,
        ExpSlider,
    }

    enum Buttons
    {
        OpenPagerButton,
        OpenMapButton,
        OpenSkillButton,
    }
    #endregion

    public override bool Init()
    {
        if (base.Init() == false) return false;

        BindObjects(typeof(GameObjects));
        BindTexts(typeof(Texts));
        BindImages(typeof(Images));
        BindSliders(typeof(Sliders));
        BindButtons(typeof(Buttons));

        GetButton((int)Buttons.OpenPagerButton).gameObject.BindEvent(_ => Managers.UI.ShowPopupUI<UI_PagerPopup>());
        GetButton((int)Buttons.OpenMapButton).gameObject.BindEvent(_ => Managers.UI.ShowPopupUI<UI_MapPopup>());
        GetButton((int)Buttons.OpenSkillButton).gameObject.BindEvent(_ => Managers.UI.ShowPopupUI<UI_SkillTreePopup>());

        Managers.Event.AddEvent(EEventType.MoneyChanged,    RefreshMoney);
        Managers.Event.AddEvent(EEventType.FameChanged,     RefreshFame);
        Managers.Event.AddEvent(EEventType.LevelChanged,    RefreshLevel);
        Managers.Event.AddEvent(EEventType.ExpChanged,      RefreshExp);
        Managers.Event.AddEvent(EEventType.SuspicionChanged,RefreshSuspicion);

        Refresh();
        return true;
    }

    void Refresh()
    {
        RefreshMoney();
        RefreshFame();
        RefreshLevel();
        RefreshExp();
        RefreshSuspicion();
    }

    void RefreshMoney()
    {
        GetText((int)Texts.MoneyText).text = Util.FormatMoney(Managers.Game.Money);
    }

    void RefreshFame()
    {
        GetSlider((int)Sliders.FameSlider).value = Util.GetFameGaugeValue(Managers.Game.Fame) / 99f;

        EFameGrade grade = Managers.Game.FameGrade;
        string sym = grade switch
        {
            EFameGrade.Club    => "♣",
            EFameGrade.Heart   => "♥",
            EFameGrade.Diamond => "◆",
            EFameGrade.Spade   => "♠",
            _ => "?"
        };
        GetText((int)Texts.FameGradeText).text = sym;
    }

    void RefreshLevel()
    {
        GetText((int)Texts.LevelText).text = $"Lv.{Managers.Game.PlayerLevel}";
    }

    void RefreshExp()
    {
        // 슬라이더 비율: 현재 Exp / 다음 레벨 요구치
        var s = GetSlider((int)Sliders.ExpSlider);
        if (s != null) s.value = Mathf.Clamp01(Managers.Game.Exp / 1000f);
    }

    void RefreshSuspicion()
    {
        int s = Managers.Game.Suspicion;
        var d1 = GetImage((int)Images.SuspicionDot1);
        var d2 = GetImage((int)Images.SuspicionDot2);
        if (d1) d1.color = s >= 1 ? new Color(1f, 0.9f, 0.1f) : Color.gray;
        if (d2) d2.color = s >= 2 ? new Color(1f, 0.2f, 0.2f) : Color.gray;
    }

    void OnDestroy()
    {
        Managers.Event?.RemoveEvent(EEventType.MoneyChanged,     RefreshMoney);
        Managers.Event?.RemoveEvent(EEventType.FameChanged,      RefreshFame);
        Managers.Event?.RemoveEvent(EEventType.LevelChanged,     RefreshLevel);
        Managers.Event?.RemoveEvent(EEventType.ExpChanged,       RefreshExp);
        Managers.Event?.RemoveEvent(EEventType.SuspicionChanged, RefreshSuspicion);
    }
}
