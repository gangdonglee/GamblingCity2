using TMPro;
using UnityEngine;
using static Define;

public class UI_Toast : UI_Base
{
    enum Texts { MessageText }
    enum Images { BgImage }

    public override bool Init()
    {
        if (base.Init() == false) return false;
        BindTexts(typeof(Texts));
        BindImages(typeof(Images));
        Managers.UI.SetCanvas(gameObject, isToast: true);
        return true;
    }

    public void SetInfo(string message, EUIToastColor color)
    {
        Init();
        GetText((int)Texts.MessageText).text = message;

        Color c = Color.black;
        switch (color)
        {
            case EUIToastColor.Red:    c = new Color(0.85f, 0.15f, 0.15f, 0.9f); break;
            case EUIToastColor.Yellow: c = new Color(0.95f, 0.85f, 0.1f, 0.9f);  break;
            case EUIToastColor.Blue:   c = new Color(0.15f, 0.4f, 0.9f, 0.9f);   break;
            case EUIToastColor.Green:  c = new Color(0.2f, 0.7f, 0.3f, 0.9f);    break;
            case EUIToastColor.Black:  c = new Color(0.05f, 0.05f, 0.05f, 0.9f); break;
        }
        var img = GetImage((int)Images.BgImage);
        if (img != null) img.color = c;
    }
}
