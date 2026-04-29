using System.Collections.Generic;
using System.Linq;
using static Define;

/// <summary>
/// 기획서 포커 족보 평가기. 카드 배열을 받아 EPokerHand 등급을 산출.
/// 무늬 서열: 스페이드 > 다이아 > 하트 > 클로버 (ECardSuit enum 순서가 곧 강함).
/// </summary>
public static class PokerHandEvaluator
{
    public static EPokerHand Evaluate(IList<Card> cards)
    {
        if (cards == null || cards.Count == 0) return EPokerHand.Top;

        // 5장 단위로 가능한 모든 조합 평가 후 최강 반환 (간이 구현)
        if (cards.Count <= 5)
            return EvaluateFive(cards);

        EPokerHand best = EPokerHand.Top;
        var indices = Enumerable.Range(0, cards.Count).ToArray();
        foreach (var combo in Combinations(indices, 5))
        {
            var subset = combo.Select(i => cards[i]).ToList();
            var rank = EvaluateFive(subset);
            if (rank > best) best = rank;
        }
        return best;
    }

    static EPokerHand EvaluateFive(IList<Card> hand)
    {
        if (hand.Count < 5) return EvaluateUnder5(hand);

        var ranks = hand.Select(c => c.RankValue).OrderBy(v => v).ToList();
        bool flush     = hand.All(c => c.Suit == hand[0].Suit);
        bool straight  = IsStraight(ranks, out bool backStraight, out bool mountain);

        var groups = ranks.GroupBy(r => r).Select(g => g.Count()).OrderByDescending(c => c).ToList();

        if (flush && straight && mountain && IsRoyal(ranks)) return EPokerHand.RoyalStraightFlush;
        if (flush && straight && backStraight)               return EPokerHand.BackStraightFlush;
        if (flush && straight)                               return EPokerHand.StraightFlush;
        if (groups[0] == 4)                                  return EPokerHand.FourCard;
        if (groups[0] == 3 && groups[1] == 2)                return EPokerHand.FullHouse;
        if (flush)                                           return EPokerHand.Flush;
        if (mountain)                                        return EPokerHand.Mountain;
        if (backStraight)                                    return EPokerHand.BackStraight;
        if (straight)                                        return EPokerHand.Straight;
        if (groups[0] == 3)                                  return EPokerHand.Triple;
        if (groups[0] == 2 && groups[1] == 2)                return EPokerHand.TwoPair;
        if (groups[0] == 2)                                  return EPokerHand.OnePair;
        return EPokerHand.Top;
    }

    static EPokerHand EvaluateUnder5(IList<Card> hand)
    {
        var groups = hand.GroupBy(c => c.Rank).Select(g => g.Count()).OrderByDescending(c => c).ToList();
        if (groups.Count > 0 && groups[0] >= 3) return EPokerHand.Triple;
        if (groups.Count > 1 && groups[0] == 2 && groups[1] == 2) return EPokerHand.TwoPair;
        if (groups.Count > 0 && groups[0] == 2) return EPokerHand.OnePair;
        return EPokerHand.Top;
    }

    static bool IsStraight(List<int> sorted, out bool backStraight, out bool mountain)
    {
        backStraight = false;
        mountain = false;

        // 백스트레이트: A,2,3,4,5
        if (sorted.SequenceEqual(new[] { 1, 2, 3, 4, 5 }))
        {
            backStraight = true;
            return true;
        }
        // 마운틴: 10,J,Q,K,A
        if (sorted.SequenceEqual(new[] { 1, 10, 11, 12, 13 }))
        {
            mountain = true;
            return true;
        }
        for (int i = 1; i < sorted.Count; i++)
            if (sorted[i] != sorted[i - 1] + 1) return false;
        return true;
    }

    static bool IsRoyal(List<int> sorted)
    {
        return sorted.SequenceEqual(new[] { 1, 10, 11, 12, 13 });
    }

    /// <summary>족보 → 카테고리(낮은판돈/높은판돈 확률표 인덱싱용).</summary>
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
