using static Define;

public class UI_LoadGamePopup : UI_Popup
{
    enum GameObjects { SlotContainer }
    enum Buttons     { LoadButton, BackButton }

    public override bool Init()
    {
        if (base.Init() == false) return false;

        BindObjects(typeof(GameObjects));
        BindButtons(typeof(Buttons));

        GetButton((int)Buttons.LoadButton).gameObject.BindEvent(_ => OnClickLoad());
        GetButton((int)Buttons.BackButton).gameObject.BindEvent(_ => ClosePopupUI());

        Refresh();
        return true;
    }

    int _selectedSlot = -1;

    void Refresh()
    {
        var slots = Managers.Save.GetAllSlotInfos();
        // TODO: SlotContainer 에 UI_SaveSlotItem 인스턴스화 후 슬롯 정보 바인딩
    }

    void OnClickLoad()
    {
        if (_selectedSlot < 0) return;
        var data = Managers.Save.Load(_selectedSlot);
        if (data == null) return;

        Managers.Game.LoadFromSave(data);
        Managers.Scene.LoadScene(EScene.GameScene);
    }
}
