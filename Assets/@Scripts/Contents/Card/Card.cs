using static Define;

[System.Serializable]
public struct Card
{
    public ECardSuit Suit;
    public ECardRank Rank;
    public bool IsOpen;        // 오픈된 카드 (포커: 1장 오픈)
    public bool IsHidden;      // 관전자 스킬로 숨긴 카드

    public Card(ECardSuit suit, ECardRank rank)
    {
        Suit = suit;
        Rank = rank;
        IsOpen = false;
        IsHidden = false;
    }

    /// <summary>포커 점수용 (A를 14로 취급할지는 게임 규칙에서 처리).</summary>
    public int RankValue => (int)Rank;

    public override string ToString()
    {
        // 무늬: Segoe UI Symbol fallback 등록 후 정상 표시 (Tools > Gambling > Setup Symbol Font).
        string suit = Suit switch
        {
            ECardSuit.Spade   => "♠",
            ECardSuit.Heart   => "♥",
            ECardSuit.Diamond => "◆",
            ECardSuit.Club    => "♣",
            _ => "?"
        };
        string rank = Rank switch
        {
            ECardRank.Ace   => "A",
            ECardRank.Jack  => "J",
            ECardRank.Queen => "Q",
            ECardRank.King  => "K",
            _ => ((int)Rank).ToString()
        };
        return $"{suit}{rank}";
    }
}
