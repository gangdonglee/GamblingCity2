using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Define;

/// <summary>
/// 삐삐(핸드폰) UI - 메인/서브 미션 메시지 목록.
/// </summary>
public class UI_PagerPopup : UI_Popup
{
    enum GameObjects
    {
        ContentObject,
        MessageListContainer,
        DetailPanel,
        EmptyHint,
    }

    enum Texts
    {
        DetailSenderText,
        DetailContentText,
    }

    enum Buttons
    {
        AcceptButton,
        DeclineButton,
        CloseButton,
    }

    MissionRuntime _selected;

    public override bool Init()
    {
        if (base.Init() == false) return false;

        BindObjects(typeof(GameObjects));
        BindTexts(typeof(Texts));
        BindButtons(typeof(Buttons));

        GetButton((int)Buttons.AcceptButton).gameObject.BindEvent(_ => OnClickAccept());
        GetButton((int)Buttons.DeclineButton).gameObject.BindEvent(_ => OnClickDecline());
        GetButton((int)Buttons.CloseButton).gameObject.BindEvent(_ => ClosePopupUI());

        Managers.Event.AddEvent(EEventType.PagerMessageReceived, OnNewMessage);
        Refresh();
        return true;
    }

    void Refresh()
    {
        // TODO: SubItem 으로 메시지 슬롯 생성
        var emptyHint = GetObject((int)GameObjects.EmptyHint);
        if (emptyHint) emptyHint.SetActive(Managers.Mission.Inbox.Count == 0);
    }

    void OnNewMessage(object _) => Refresh();

    public void Select(MissionRuntime mission)
    {
        _selected = mission;
        if (Managers.Data.MissionDic.TryGetValue(mission.MissionId, out var data))
        {
            GetText((int)Texts.DetailSenderText).text = data.SenderName;
            GetText((int)Texts.DetailContentText).text = data.ContentText;
        }
    }

    void OnClickAccept()
    {
        if (_selected == null) return;
        if (Managers.Mission.TryAccept(_selected.MissionId))
            ClosePopupUI();
    }

    void OnClickDecline()
    {
        _selected = null;
        Refresh();
    }

    void OnDestroy()
    {
        Managers.Event?.RemoveEvent(EEventType.PagerMessageReceived, OnNewMessage);
    }
}
