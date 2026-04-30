using UnityEngine;
using static Define;

// 카드 1장 시각 표시. TMP "♠A" 텍스트 + 무늬별 색상 + 앞/뒷면 토글.
public class UI_CardItem : UI_Base
{
    enum Texts
    {
        CardLabel,
    }
    enum GameObjects
    {
        FrontPanel,
        BackPanel,
    }

    Card _card;
    bool _faceUp;

    public override bool Init()
    {
        if (base.Init() == false) return false;
        BindTexts(typeof(Texts));
        BindObjects(typeof(GameObjects));
        return true;
    }

    public void SetCard(Card card, bool faceUp)
    {
        if (!_init) Init();
        _card = card;
        _faceUp = faceUp;
        Refresh();
    }

    void Refresh()
    {
        var label = GetText((int)Texts.CardLabel);
        var front = GetObject((int)GameObjects.FrontPanel);
        var back  = GetObject((int)GameObjects.BackPanel);

        front?.SetActive(_faceUp);
        back?.SetActive(!_faceUp);

        if (label == null) return;

        if (_faceUp)
        {
            label.text = _card.ToString();
            bool red = _card.Suit == ECardSuit.Heart || _card.Suit == ECardSuit.Diamond;
            label.color = red ? new Color(0.85f, 0.1f, 0.1f) : Color.black;
        }
        else
        {
            label.text = string.Empty;
        }
    }
}
