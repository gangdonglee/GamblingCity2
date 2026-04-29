using System.Collections.Generic;
using System.Linq;
using static Define;

// 평가 결과: 족보 + tiebreaker 배열 + 5장 베스트 조합의 최강 무늬.
// 비교 우선순위: Rank > Tiebreakers (lexicographic) > HighestSuit (Spade=0이 강함).
public readonly struct PokerHandResult : System.IComparable<PokerHandResult>
{
    public readonly EPokerHand Rank;
    public readonly int[] Tiebreakers;       // A=14로 인코딩 (백스트레이트는 top=5만 들어감)
    public readonly ECardSuit HighestSuit;   // 5장 중 가장 강한 무늬

    public PokerHandResult(EPokerHand rank, int[] tiebreakers, ECardSuit highestSuit)
    {
        Rank = rank;
        Tiebreakers = tiebreakers ?? System.Array.Empty<int>();
        HighestSuit = highestSuit;
    }

    public int CompareTo(PokerHandResult other)
    {
        int c = ((int)Rank).CompareTo((int)other.Rank);
        if (c != 0) return c;

        int min = System.Math.Min(Tiebreakers.Length, other.Tiebreakers.Length);
        for (int i = 0; i < min; i++)
        {
            c = Tiebreakers[i].CompareTo(other.Tiebreakers[i]);
            if (c != 0) return c;
        }

        // 무늬: Spade(0) > Diamond(1) > Heart(2) > Club(3). 작을수록 강함이라 부호 반전.
        return -((int)HighestSuit).CompareTo((int)other.HighestSuit);
    }

    public override string ToString()
        => $"{Rank}[{string.Join(",", Tiebreakers)}|{HighestSuit}]";
}

// 기획서 §5.2 13족보 평가. 7장까지 받으면 5장 베스트 조합 선택.
public static class PokerHandEvaluator
{
    public static EPokerHand Evaluate(IList<Card> cards) => EvaluateDetailed(cards).Rank;

    public static int Compare(IList<Card> a, IList<Card> b)
        => EvaluateDetailed(a).CompareTo(EvaluateDetailed(b));

    public static PokerHandResult EvaluateDetailed(IList<Card> cards)
    {
        if (cards == null || cards.Count == 0)
            return new PokerHandResult(EPokerHand.Top, System.Array.Empty<int>(), ECardSuit.Club);

        if (cards.Count < 5)
            return EvaluateUnder5(cards);

        PokerHandResult best = default;
        bool first = true;
        var indices = Enumerable.Range(0, cards.Count).ToArray();
        foreach (var combo in Combinations(indices, 5))
        {
            var subset = combo.Select(i => cards[i]).ToList();
            var r = EvaluateFive(subset);
            if (first || r.CompareTo(best) > 0)
            {
                best = r;
                first = false;
            }
        }
        return best;
    }

    public static EPokerHandCategory GetCategory(EPokerHand hand)
    {
        switch (hand)
        {
            case EPokerHand.Top:                return EPokerHandCategory.NoMade;
            case EPokerHand.OnePair:
            case EPokerHand.TwoPair:            return EPokerHandCategory.Pair;
            case EPokerHand.Triple:
            case EPokerHand.Straight:
            case EPokerHand.BackStraight:       return EPokerHandCategory.MadeLow;
            case EPokerHand.Mountain:
            case EPokerHand.Flush:
            case EPokerHand.FullHouse:          return EPokerHandCategory.MadeHigh;
            case EPokerHand.FourCard:
            case EPokerHand.StraightFlush:
            case EPokerHand.BackStraightFlush:
            case EPokerHand.RoyalStraightFlush: return EPokerHandCategory.RoyalMade;
        }
        return EPokerHandCategory.NoMade;
    }

    // --- 내부 ---

    static int AceTo14(int rank) => rank == 1 ? 14 : rank;

    static PokerHandResult EvaluateFive(IList<Card> hand)
    {
        var raw = hand.Select(c => (int)c.Rank).OrderBy(v => v).ToList();
        bool flush = hand.All(c => c.Suit == hand[0].Suit);
        bool straight = IsStraight(raw, out bool back, out bool mountain);
        ECardSuit highestSuit = hand.Min(c => c.Suit);

        // 그룹: count 내림차순, 동일 카운트 내에서는 rank 내림차순(A=14 기준)
        var groups = hand.GroupBy(c => (int)c.Rank)
                         .Select(g => new { Rank = AceTo14(g.Key), Count = g.Count() })
                         .OrderByDescending(g => g.Count)
                         .ThenByDescending(g => g.Rank)
                         .ToList();

        if (flush && straight && mountain && IsRoyal(raw))
            return new PokerHandResult(EPokerHand.RoyalStraightFlush, new[] { 14 }, highestSuit);
        if (flush && straight && back)
            return new PokerHandResult(EPokerHand.BackStraightFlush, new[] { 5 }, highestSuit);
        if (flush && straight)
            return new PokerHandResult(EPokerHand.StraightFlush, new[] { raw.Last() }, highestSuit);
        if (groups[0].Count == 4)
            return new PokerHandResult(EPokerHand.FourCard, new[] { groups[0].Rank, groups[1].Rank }, highestSuit);
        if (groups[0].Count == 3 && groups[1].Count == 2)
            return new PokerHandResult(EPokerHand.FullHouse, new[] { groups[0].Rank, groups[1].Rank }, highestSuit);
        if (flush)
        {
            var tb = raw.Select(AceTo14).OrderByDescending(v => v).ToArray();
            return new PokerHandResult(EPokerHand.Flush, tb, highestSuit);
        }
        if (mountain)
            return new PokerHandResult(EPokerHand.Mountain, new[] { 14 }, highestSuit);
        if (back)
            return new PokerHandResult(EPokerHand.BackStraight, new[] { 5 }, highestSuit);
        if (straight)
            return new PokerHandResult(EPokerHand.Straight, new[] { raw.Last() }, highestSuit);
        if (groups[0].Count == 3)
        {
            var tb = new[] { groups[0].Rank, groups[1].Rank, groups[2].Rank };
            return new PokerHandResult(EPokerHand.Triple, tb, highestSuit);
        }
        if (groups[0].Count == 2 && groups[1].Count == 2)
            return new PokerHandResult(EPokerHand.TwoPair, new[] { groups[0].Rank, groups[1].Rank, groups[2].Rank }, highestSuit);
        if (groups[0].Count == 2)
            return new PokerHandResult(EPokerHand.OnePair, new[] { groups[0].Rank, groups[1].Rank, groups[2].Rank, groups[3].Rank }, highestSuit);

        var topTb = raw.Select(AceTo14).OrderByDescending(v => v).ToArray();
        return new PokerHandResult(EPokerHand.Top, topTb, highestSuit);
    }

    static PokerHandResult EvaluateUnder5(IList<Card> hand)
    {
        // 4장 이하: 페어/투페어/트리플만 의미 있음 (스트레이트/플러시 불가)
        ECardSuit highestSuit = hand.Min(c => c.Suit);
        var groups = hand.GroupBy(c => (int)c.Rank)
                         .Select(g => new { Rank = AceTo14(g.Key), Count = g.Count() })
                         .OrderByDescending(g => g.Count)
                         .ThenByDescending(g => g.Rank)
                         .ToList();

        if (groups[0].Count >= 3)
        {
            var tb = new List<int> { groups[0].Rank };
            for (int i = 1; i < groups.Count; i++) tb.Add(groups[i].Rank);
            return new PokerHandResult(EPokerHand.Triple, tb.ToArray(), highestSuit);
        }
        if (groups.Count > 1 && groups[0].Count == 2 && groups[1].Count == 2)
        {
            var tb = new List<int> { groups[0].Rank, groups[1].Rank };
            if (groups.Count > 2) tb.Add(groups[2].Rank);
            return new PokerHandResult(EPokerHand.TwoPair, tb.ToArray(), highestSuit);
        }
        if (groups[0].Count == 2)
        {
            var tb = new List<int> { groups[0].Rank };
            for (int i = 1; i < groups.Count; i++) tb.Add(groups[i].Rank);
            return new PokerHandResult(EPokerHand.OnePair, tb.ToArray(), highestSuit);
        }
        var topTb = hand.Select(c => AceTo14((int)c.Rank)).OrderByDescending(v => v).ToArray();
        return new PokerHandResult(EPokerHand.Top, topTb, highestSuit);
    }

    static bool IsStraight(List<int> sorted, out bool back, out bool mountain)
    {
        back = false;
        mountain = false;
        if (sorted.SequenceEqual(new[] { 1, 2, 3, 4, 5 }))    { back = true; return true; }
        if (sorted.SequenceEqual(new[] { 1, 10, 11, 12, 13 })){ mountain = true; return true; }
        for (int i = 1; i < sorted.Count; i++)
            if (sorted[i] != sorted[i - 1] + 1) return false;
        return true;
    }

    static bool IsRoyal(List<int> sorted) => sorted.SequenceEqual(new[] { 1, 10, 11, 12, 13 });

    static IEnumerable<int[]> Combinations(int[] arr, int k)
    {
        int n = arr.Length;
        int[] idx = new int[k];
        for (int i = 0; i < k; i++) idx[i] = i;

        while (true)
        {
            yield return idx.Select(i => arr[i]).ToArray();

            int t = k - 1;
            while (t >= 0 && idx[t] == n - k + t) t--;
            if (t < 0) yield break;

            idx[t]++;
            for (int i = t + 1; i < k; i++) idx[i] = idx[i - 1] + 1;
        }
    }
}
