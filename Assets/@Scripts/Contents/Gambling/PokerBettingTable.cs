using System.Collections.Generic;
using static Define;

/// <summary>
/// 기획서 NPC 베팅 확률표.
/// 받은 카드 수(4~7) × 판돈수준(낮음/높음) × 족보 카테고리 → [Call, Half, AllIn, Die] 가중치.
/// </summary>
public static class PokerBettingTable
{
    // [handCount(4~7)] [potHigh?0:1] [category] → float[4] {Call, Half, AllIn, Die}
    static readonly Dictionary<(int hand, bool highPot, EPokerHandCategory cat), float[]> _table =
        new Dictionary<(int, bool, EPokerHandCategory), float[]>
        {
            // 4장, 낮은 판돈
            { (4, false, EPokerHandCategory.Pair),       new[] { 80f, 19f,  0.01f, 0.99f } },
            { (4, false, EPokerHandCategory.MadeLow),    new[] { 49f, 50f,  0.9f,  0.1f  } },
            { (4, false, EPokerHandCategory.MadeHigh),   new[] { 29f, 70f,  0.9f,  0.1f  } },
            { (4, false, EPokerHandCategory.RoyalMade),  new[] { 19f, 80f,  0.99f, 0.01f } },
            { (4, false, EPokerHandCategory.NoMade),     new[] { 75f, 15f,  0f,   10f    } },

            // 4장, 높은 판돈
            { (4, true,  EPokerHandCategory.Pair),       new[] { 50f,  0.99f, 0.01f, 49f } },
            { (4, true,  EPokerHandCategory.MadeLow),    new[] { 80f, 15f,  0.1f,  4.9f  } },
            { (4, true,  EPokerHandCategory.MadeHigh),   new[] { 70f, 29f,  0.9f,  0.1f  } },
            { (4, true,  EPokerHandCategory.RoyalMade),  new[] {  9f, 90f,  0.99f, 0.01f } },
            { (4, true,  EPokerHandCategory.NoMade),     new[] { 39f,  1f,  0f,   60f    } },

            // 5장, 낮은
            { (5, false, EPokerHandCategory.Pair),       new[] { 80f,  4.99f, 0.01f, 15f } },
            { (5, false, EPokerHandCategory.MadeLow),    new[] { 49f, 50f,  0.9f,  0.1f  } },
            { (5, false, EPokerHandCategory.MadeHigh),   new[] { 29f, 70f,  0.9f,  0.1f  } },
            { (5, false, EPokerHandCategory.RoyalMade),  new[] { 19f, 80f,  0.99f, 0.01f } },
            { (5, false, EPokerHandCategory.NoMade),     new[] { 49f,  1f,  0f,   50f    } },

            // 5장, 높은
            { (5, true,  EPokerHandCategory.Pair),       new[] { 19f,  0.99f, 0.01f, 80f } },
            { (5, true,  EPokerHandCategory.MadeLow),    new[] { 80f,  9.9f, 0.1f, 10f   } },
            { (5, true,  EPokerHandCategory.MadeHigh),   new[] { 80f,  9.9f, 0.1f, 10f   } },
            { (5, true,  EPokerHandCategory.RoyalMade),  new[] {  9f, 90f,  0.9f,  0.1f  } },
            { (5, true,  EPokerHandCategory.NoMade),     new[] { 29f,  1f,  0f,   70f    } },

            // 6장, 낮은
            { (6, false, EPokerHandCategory.Pair),       new[] { 75f,  4.99f, 0.01f, 20f } },
            { (6, false, EPokerHandCategory.MadeLow),    new[] { 49f, 50f,  0.9f,  0.1f  } },
            { (6, false, EPokerHandCategory.MadeHigh),   new[] { 29f, 70f,  0.9f,  0.1f  } },
            { (6, false, EPokerHandCategory.RoyalMade),  new[] { 19f, 80f,  0.99f, 0.01f } },
            { (6, false, EPokerHandCategory.NoMade),     new[] { 40f,  1f,  0f,   59f    } },

            // 6장, 높은
            { (6, true,  EPokerHandCategory.Pair),       new[] { 14f,  0.99f, 0.01f, 85f } },
            { (6, true,  EPokerHandCategory.MadeLow),    new[] { 75f,  9.9f, 0.1f, 20f   } },
            { (6, true,  EPokerHandCategory.MadeHigh),   new[] { 75f,  9.9f, 0.1f, 15f   } },
            { (6, true,  EPokerHandCategory.RoyalMade),  new[] {  9f, 90f,  0.99f, 0.01f } },
            { (6, true,  EPokerHandCategory.NoMade),     new[] {  9f,  1f,  0f,   90f    } },

            // 7장, 낮은
            { (7, false, EPokerHandCategory.Pair),       new[] { 60f,  4.99f, 0.01f, 35f } },
            { (7, false, EPokerHandCategory.MadeLow),    new[] { 49f, 50f,  0.9f,  0.1f  } },
            { (7, false, EPokerHandCategory.MadeHigh),   new[] { 39f, 60f,  0.9f,  0.1f  } },
            { (7, false, EPokerHandCategory.RoyalMade),  new[] { 19f, 80f,  0.99f, 0.01f } },
            { (7, false, EPokerHandCategory.NoMade),     new[] { 39f,  1f,  0f,   60f    } },

            // 7장, 높은
            { (7, true,  EPokerHandCategory.Pair),       new[] { 14f,  0.99f, 0.01f, 85f } },
            { (7, true,  EPokerHandCategory.MadeLow),    new[] { 70f,  9.9f, 0.1f, 25f   } },
            { (7, true,  EPokerHandCategory.MadeHigh),   new[] { 75f,  9.9f, 0.1f, 15f   } },
            { (7, true,  EPokerHandCategory.RoyalMade),  new[] {  9f, 90f,  0.99f, 0.01f } },
            { (7, true,  EPokerHandCategory.NoMade),     new[] {  9f,  1f,  0f,   90f    } },
        };

    /// <summary>
    /// 베팅 결정. potHigh 는 판돈이 NPC 시작 자금의 50% 이상인지 여부.
    /// 페어/노메이드 + 높은 판돈 + 직전 하프 콜 조합엔 49/49/0.5/0.5 적용 (기획서).
    /// </summary>
    public static EBettingAction Decide(int handCount, bool potHigh, EPokerHandCategory cat, bool lastWasHalf)
    {
        if (potHigh && (cat == EPokerHandCategory.Pair || cat == EPokerHandCategory.NoMade) && lastWasHalf)
            return RollFromWeights(new[] { 49f, 49f, 0.5f, 0.5f });

        int hc = UnityEngine.Mathf.Clamp(handCount, 4, 7);
        if (_table.TryGetValue((hc, potHigh, cat), out var weights))
            return RollFromWeights(weights);

        return EBettingAction.Call;
    }

    static EBettingAction RollFromWeights(float[] w)
    {
        int idx = Util.PickWeightedIndex(w);
        switch (idx)
        {
            case 0: return EBettingAction.Call;
            case 1: return EBettingAction.Half;
            case 2: return EBettingAction.AllIn;
            case 3: return EBettingAction.Die;
        }
        return EBettingAction.Call;
    }
}
