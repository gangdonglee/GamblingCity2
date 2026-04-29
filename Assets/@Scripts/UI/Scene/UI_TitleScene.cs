using static Define;

public class UI_TitleScene : UI_Scene
{
    enum Buttons
    {
        StartButton,
        LoadButton,
        SettingButton,
        ExitButton,
    }

    public override bool Init()
    {
        if (base.Init() == false) return false;

        BindButtons(typeof(Buttons));

        GetButton((int)Buttons.StartButton).gameObject.BindEvent(_ => OnClickStart());
        GetButton((int)Buttons.LoadButton).gameObject.BindEvent(_ => Managers.UI.ShowPopupUI<UI_LoadGamePopup>());
        GetButton((int)Buttons.SettingButton).gameObject.BindEvent(_ => Managers.UI.ShowPopupUI<UI_SettingsPopup>());
        GetButton((int)Buttons.ExitButton).gameObject.BindEvent(_ => OnClickExit());
        return true;
    }

    void OnClickStart()
    {
        Managers.Scene.LoadScene(EScene.GameScene);
    }

    void OnClickExit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        UnityEngine.Application.Quit();
#endif
    }
}
