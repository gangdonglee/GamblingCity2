using System;
using System.Collections.Generic;
using static Define;

public class Deck
{
    readonly List<Card> _cards = new List<Card>(CARD_PER_DECK);
    public int Count => _cards.Count;

    public Deck()
    {
        Reset();
    }

    public void Reset()
    {
        _cards.Clear();
        foreach (ECardSuit s in Enum.GetValues(typeof(ECardSuit)))
        {
            for (int r = 1; r <= 13; r++)
                _cards.Add(new Card(s, (ECardRank)r));
        }
    }

    public void Shuffle() => _cards.Shuffle();

    public Card Draw()
    {
        if (_cards.Count == 0) Reset();
        Card c = _cards[_cards.Count - 1];
        _cards.RemoveAt(_cards.Count - 1);
        return c;
    }

    /// <summary>관전자 스킬로 카드를 덱 바닥에 추가한다 (지속턴 종료 시 자동 사라진 카드).</summary>
    public void Push(Card card) => _cards.Insert(0, card);
}
