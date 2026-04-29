using UnityEngine;
using static Define;

public class UI_SettingsPopup : UI_Popup
{
    enum Sliders { MasterSlider, MusicSlider, EffectSlider }
    enum Toggles { FullScreenToggle }
    enum Buttons { CloseButton }

    public override bool Init()
    {
        if (base.Init() == false) return false;

        BindSliders(typeof(Sliders));
        BindToggles(typeof(Toggles));
        BindButtons(typeof(Buttons));

        GetSlider((int)Sliders.MasterSlider).onValueChanged.AddListener(v => Managers.Sound.SetVolume(ESound.Bgm, v));
        GetSlider((int)Sliders.MusicSlider).onValueChanged.AddListener(v => Managers.Sound.SetVolume(ESound.SubBgm, v));
        GetSlider((int)Sliders.EffectSlider).onValueChanged.AddListener(v => Managers.Sound.SetVolume(ESound.Effect, v));

        GetToggle((int)Toggles.FullScreenToggle).onValueChanged.AddListener(b => Screen.fullScreen = b);

        GetButton((int)Buttons.CloseButton).gameObject.BindEvent(_ => ClosePopupUI());
        return true;
    }
}
