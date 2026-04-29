public class UI_MapPopup : UI_Popup
{
    enum Buttons { CloseButton }

    public override bool Init()
    {
        if (base.Init() == false) return false;
        BindButtons(typeof(Buttons));
        GetButton((int)Buttons.CloseButton).gameObject.BindEvent(_ => ClosePopupUI());
        // TODO: 지도 마커 렌더링 (Managers.Map.Markers 기반)
        return true;
    }
}
