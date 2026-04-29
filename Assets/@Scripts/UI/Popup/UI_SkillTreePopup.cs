using static Define;

/// <summary>
/// 스킬 트리 (설계자/관전자/마술사) 노드별 등록 UI.
/// </summary>
public class UI_SkillTreePopup : UI_Popup
{
    enum Buttons
    {
        DesignerButton,
        ObserverButton,
        MagicianButton,
        CloseButton,
    }

    enum Texts
    {
        SkillPointText,
        DesignerLevelText,
        ObserverLevelText,
        MagicianLevelText,
    }

    public override bool Init()
    {
        if (base.Init() == false) return false;

        BindButtons(typeof(Buttons));
        BindTexts(typeof(Texts));

        GetButton((int)Buttons.DesignerButton).gameObject.BindEvent(_ => Learn(ETazzaSkill.Designer));
        GetButton((int)Buttons.ObserverButton).gameObject.BindEvent(_ => Learn(ETazzaSkill.Observer));
        GetButton((int)Buttons.MagicianButton).gameObject.BindEvent(_ => Learn(ETazzaSkill.Magician));
        GetButton((int)Buttons.CloseButton).gameObject.BindEvent(_ => ClosePopupUI());

        Managers.Event.AddEvent(EEventType.SkillPointChanged, Refresh);
        Refresh();
        return true;
    }

    void Learn(ETazzaSkill s)
    {
        if (Managers.Skill.TryLearnSkill(s) == false)
            Managers.UI.ShowToast("스킬 포인트가 부족합니다", EUIToastColor.Red);
    }

    void Refresh()
    {
        GetText((int)Texts.SkillPointText).text = $"SP {Managers.Game.Data.SkillPoints}";
        GetText((int)Texts.DesignerLevelText).text = $"Lv.{Managers.Skill.SkillLevels[ETazzaSkill.Designer]}";
        GetText((int)Texts.ObserverLevelText).text = $"Lv.{Managers.Skill.SkillLevels[ETazzaSkill.Observer]}";
        GetText((int)Texts.MagicianLevelText).text = $"Lv.{Managers.Skill.SkillLevels[ETazzaSkill.Magician]}";
    }

    void OnDestroy()
    {
        Managers.Event?.RemoveEvent(EEventType.SkillPointChanged, Refresh);
    }
}
