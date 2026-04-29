using System.Collections.Generic;
using NUnit.Framework;
using static Define;

[TestFixture]
public class PokerHandEvaluatorTests
{
    static Card C(ECardSuit s, ECardRank r) => new Card(s, r);

    static List<Card> Hand(params Card[] cards) => new List<Card>(cards);

    // --- 13족보 기본 판정 ---

    [Test]
    public void RoyalStraightFlush()
    {
        var h = Hand(
            C(ECardSuit.Spade, ECardRank.Ten),
            C(ECardSuit.Spade, ECardRank.Jack),
            C(ECardSuit.Spade, ECardRank.Queen),
            C(ECardSuit.Spade, ECardRank.King),
            C(ECardSuit.Spade, ECardRank.Ace));
        Assert.AreEqual(EPokerHand.RoyalStraightFlush, PokerHandEvaluator.Evaluate(h));
    }

    [Test]
    public void BackStraightFlush()
    {
        var h = Hand(
            C(ECardSuit.Heart, ECardRank.Ace),
            C(ECardSuit.Heart, ECardRank.Two),
            C(ECardSuit.Heart, ECardRank.Three),
            C(ECardSuit.Heart, ECardRank.Four),
            C(ECardSuit.Heart, ECardRank.Five));
        Assert.AreEqual(EPokerHand.BackStraightFlush, PokerHandEvaluator.Evaluate(h));
    }

    [Test]
    public void StraightFlush()
    {
        var h = Hand(
            C(ECardSuit.Diamond, ECardRank.Five),
            C(ECardSuit.Diamond, ECardRank.Six),
            C(ECardSuit.Diamond, ECardRank.Seven),
            C(ECardSuit.Diamond, ECardRank.Eight),
            C(ECardSuit.Diamond, ECardRank.Nine));
        Assert.AreEqual(EPokerHand.StraightFlush, PokerHandEvaluator.Evaluate(h));
    }

    [Test]
    public void FourCard()
    {
        var h = Hand(
            C(ECardSuit.Spade, ECardRank.Seven),
            C(ECardSuit.Heart, ECardRank.Seven),
            C(ECardSuit.Diamond, ECardRank.Seven),
            C(ECardSuit.Club, ECardRank.Seven),
            C(ECardSuit.Spade, ECardRank.King));
        Assert.AreEqual(EPokerHand.FourCard, PokerHandEvaluator.Evaluate(h));
    }

    [Test]
    public void FullHouse()
    {
        var h = Hand(
            C(ECardSuit.Spade, ECardRank.Eight),
            C(ECardSuit.Heart, ECardRank.Eight),
            C(ECardSuit.Diamond, ECardRank.Eight),
            C(ECardSuit.Club, ECardRank.Four),
            C(ECardSuit.Spade, ECardRank.Four));
        Assert.AreEqual(EPokerHand.FullHouse, PokerHandEvaluator.Evaluate(h));
    }

    [Test]
    public void Flush()
    {
        var h = Hand(
            C(ECardSuit.Club, ECardRank.Two),
            C(ECardSuit.Club, ECardRank.Five),
            C(ECardSuit.Club, ECardRank.Nine),
            C(ECardSuit.Club, ECardRank.Jack),
            C(ECardSuit.Club, ECardRank.King));
        Assert.AreEqual(EPokerHand.Flush, PokerHandEvaluator.Evaluate(h));
    }

    [Test]
    public void Mountain()
    {
        var h = Hand(
            C(ECardSuit.Spade, ECardRank.Ten),
            C(ECardSuit.Heart, ECardRank.Jack),
            C(ECardSuit.Diamond, ECardRank.Queen),
            C(ECardSuit.Club, ECardRank.King),
            C(ECardSuit.Heart, ECardRank.Ace));
        Assert.AreEqual(EPokerHand.Mountain, PokerHandEvaluator.Evaluate(h));
    }

    [Test]
    public void BackStraight()
    {
        var h = Hand(
            C(ECardSuit.Spade, ECardRank.Ace),
            C(ECardSuit.Heart, ECardRank.Two),
            C(ECardSuit.Diamond, ECardRank.Three),
            C(ECardSuit.Club, ECardRank.Four),
            C(ECardSuit.Heart, ECardRank.Five));
        Assert.AreEqual(EPokerHand.BackStraight, PokerHandEvaluator.Evaluate(h));
    }

    [Test]
    public void Straight()
    {
        var h = Hand(
            C(ECardSuit.Spade, ECardRank.Six),
            C(ECardSuit.Heart, ECardRank.Seven),
            C(ECardSuit.Diamond, ECardRank.Eight),
            C(ECardSuit.Club, ECardRank.Nine),
            C(ECardSuit.Heart, ECardRank.Ten));
        Assert.AreEqual(EPokerHand.Straight, PokerHandEvaluator.Evaluate(h));
    }

    [Test]
    public void Triple()
    {
        var h = Hand(
            C(ECardSuit.Spade, ECardRank.Three),
            C(ECardSuit.Heart, ECardRank.Three),
            C(ECardSuit.Diamond, ECardRank.Three),
            C(ECardSuit.Club, ECardRank.Eight),
            C(ECardSuit.Heart, ECardRank.King));
        Assert.AreEqual(EPokerHand.Triple, PokerHandEvaluator.Evaluate(h));
    }

    [Test]
    public void TwoPair()
    {
        var h = Hand(
            C(ECardSuit.Spade, ECardRank.Jack),
            C(ECardSuit.Heart, ECardRank.Jack),
            C(ECardSuit.Diamond, ECardRank.Seven),
            C(ECardSuit.Club, ECardRank.Seven),
            C(ECardSuit.Heart, ECardRank.King));
        Assert.AreEqual(EPokerHand.TwoPair, PokerHandEvaluator.Evaluate(h));
    }

    [Test]
    public void OnePair()
    {
        var h = Hand(
            C(ECardSuit.Spade, ECardRank.Queen),
            C(ECardSuit.Heart, ECardRank.Queen),
            C(ECardSuit.Diamond, ECardRank.Nine),
            C(ECardSuit.Club, ECardRank.Five),
            C(ECardSuit.Heart, ECardRank.Two));
        Assert.AreEqual(EPokerHand.OnePair, PokerHandEvaluator.Evaluate(h));
    }

    [Test]
    public void Top()
    {
        var h = Hand(
            C(ECardSuit.Spade, ECardRank.Ace),
            C(ECardSuit.Heart, ECardRank.Ten),
            C(ECardSuit.Diamond, ECardRank.Seven),
            C(ECardSuit.Club, ECardRank.Five),
            C(ECardSuit.Heart, ECardRank.Two));
        Assert.AreEqual(EPokerHand.Top, PokerHandEvaluator.Evaluate(h));
    }

    // --- A 동적 처리 ---

    [Test]
    public void Mountain_BeatsBackStraight()
    {
        var mountain = Hand(
            C(ECardSuit.Spade, ECardRank.Ten),
            C(ECardSuit.Heart, ECardRank.Jack),
            C(ECardSuit.Diamond, ECardRank.Queen),
            C(ECardSuit.Club, ECardRank.King),
            C(ECardSuit.Heart, ECardRank.Ace));
        var back = Hand(
            C(ECardSuit.Spade, ECardRank.Ace),
            C(ECardSuit.Heart, ECardRank.Two),
            C(ECardSuit.Diamond, ECardRank.Three),
            C(ECardSuit.Club, ECardRank.Four),
            C(ECardSuit.Diamond, ECardRank.Five));
        Assert.Greater(PokerHandEvaluator.Compare(mountain, back), 0,
            "마운틴(♠랭킹 7)이 백스트레이트(8)보다 강해야 함");
    }

    [Test]
    public void Top_AceIsHighest()
    {
        // Top hand에서 A는 14로 평가됨
        var aceTop = Hand(
            C(ECardSuit.Spade, ECardRank.Ace),
            C(ECardSuit.Heart, ECardRank.Ten),
            C(ECardSuit.Diamond, ECardRank.Seven),
            C(ECardSuit.Club, ECardRank.Five),
            C(ECardSuit.Heart, ECardRank.Two));
        var kingTop = Hand(
            C(ECardSuit.Spade, ECardRank.King),
            C(ECardSuit.Heart, ECardRank.Jack),
            C(ECardSuit.Diamond, ECardRank.Eight),
            C(ECardSuit.Club, ECardRank.Six),
            C(ECardSuit.Heart, ECardRank.Three));
        Assert.Greater(PokerHandEvaluator.Compare(aceTop, kingTop), 0,
            "Top 하이카드 A > K");
    }

    // --- Tiebreaker (kicker) ---

    [Test]
    public void OnePair_HigherKickerWins()
    {
        // 둘 다 J 페어. kicker A vs kicker K → A 승
        var withAceKicker = Hand(
            C(ECardSuit.Spade, ECardRank.Jack),
            C(ECardSuit.Heart, ECardRank.Jack),
            C(ECardSuit.Diamond, ECardRank.Ace),
            C(ECardSuit.Club, ECardRank.Nine),
            C(ECardSuit.Heart, ECardRank.Seven));
        var withKingKicker = Hand(
            C(ECardSuit.Club, ECardRank.Jack),
            C(ECardSuit.Diamond, ECardRank.Jack),
            C(ECardSuit.Spade, ECardRank.King),
            C(ECardSuit.Heart, ECardRank.Eight),
            C(ECardSuit.Diamond, ECardRank.Six));
        Assert.Greater(PokerHandEvaluator.Compare(withAceKicker, withKingKicker), 0);
    }

    [Test]
    public void TwoPair_HigherTopPairWins()
    {
        // K페어+5페어 vs Q페어+J페어
        var ksAndFives = Hand(
            C(ECardSuit.Spade, ECardRank.King),
            C(ECardSuit.Heart, ECardRank.King),
            C(ECardSuit.Diamond, ECardRank.Five),
            C(ECardSuit.Club, ECardRank.Five),
            C(ECardSuit.Heart, ECardRank.Two));
        var qsAndJacks = Hand(
            C(ECardSuit.Spade, ECardRank.Queen),
            C(ECardSuit.Heart, ECardRank.Queen),
            C(ECardSuit.Diamond, ECardRank.Jack),
            C(ECardSuit.Club, ECardRank.Jack),
            C(ECardSuit.Diamond, ECardRank.Three));
        Assert.Greater(PokerHandEvaluator.Compare(ksAndFives, qsAndJacks), 0);
    }

    // --- 무늬 동률 (Spade > Diamond > Heart > Club) ---

    [Test]
    public void SameRanks_HigherSuitWins()
    {
        // 둘 다 J페어 + 같은 kicker(A,9,7). A에는 ♠ 포함, B에는 ♠ 없음 → A 승
        var withSpade = Hand(
            C(ECardSuit.Spade,   ECardRank.Jack),    // ♠J
            C(ECardSuit.Heart,   ECardRank.Jack),    // ♥J
            C(ECardSuit.Diamond, ECardRank.Ace),     // ♦A
            C(ECardSuit.Club,    ECardRank.Nine),    // ♣9
            C(ECardSuit.Heart,   ECardRank.Seven));  // ♥7
        var withoutSpade = Hand(
            C(ECardSuit.Club,    ECardRank.Jack),    // ♣J
            C(ECardSuit.Diamond, ECardRank.Jack),    // ♦J
            C(ECardSuit.Heart,   ECardRank.Ace),     // ♥A
            C(ECardSuit.Heart,   ECardRank.Nine),    // ♥9
            C(ECardSuit.Diamond, ECardRank.Seven));  // ♦7
        Assert.Greater(PokerHandEvaluator.Compare(withSpade, withoutSpade), 0);
    }

    // --- 7장 베스트 5장 선택 ---

    [Test]
    public void SevenCards_PicksBestFive()
    {
        // 7장 중 5장 선택해 풀하우스 만들 수 있어야 함
        var h = Hand(
            C(ECardSuit.Spade,   ECardRank.Eight),
            C(ECardSuit.Heart,   ECardRank.Eight),
            C(ECardSuit.Diamond, ECardRank.Eight),
            C(ECardSuit.Club,    ECardRank.Four),
            C(ECardSuit.Spade,   ECardRank.Four),
            C(ECardSuit.Heart,   ECardRank.Two),
            C(ECardSuit.Diamond, ECardRank.Three));
        Assert.AreEqual(EPokerHand.FullHouse, PokerHandEvaluator.Evaluate(h));
    }

    // --- 4장 이하 (포커 진행 초기) ---

    [Test]
    public void FourCards_DetectsTriple()
    {
        var h = Hand(
            C(ECardSuit.Spade,   ECardRank.Five),
            C(ECardSuit.Heart,   ECardRank.Five),
            C(ECardSuit.Diamond, ECardRank.Five),
            C(ECardSuit.Club,    ECardRank.King));
        Assert.AreEqual(EPokerHand.Triple, PokerHandEvaluator.Evaluate(h));
    }

    [Test]
    public void FourCards_DetectsTwoPair()
    {
        var h = Hand(
            C(ECardSuit.Spade,   ECardRank.Five),
            C(ECardSuit.Heart,   ECardRank.Five),
            C(ECardSuit.Diamond, ECardRank.King),
            C(ECardSuit.Club,    ECardRank.King));
        Assert.AreEqual(EPokerHand.TwoPair, PokerHandEvaluator.Evaluate(h));
    }

    // --- 카테고리 매핑 ---

    [Test]
    public void Category_RoyalMade()
    {
        Assert.AreEqual(EPokerHandCategory.RoyalMade, PokerHandEvaluator.GetCategory(EPokerHand.RoyalStraightFlush));
        Assert.AreEqual(EPokerHandCategory.RoyalMade, PokerHandEvaluator.GetCategory(EPokerHand.BackStraightFlush));
        Assert.AreEqual(EPokerHandCategory.RoyalMade, PokerHandEvaluator.GetCategory(EPokerHand.StraightFlush));
        Assert.AreEqual(EPokerHandCategory.RoyalMade, PokerHandEvaluator.GetCategory(EPokerHand.FourCard));
    }

    [Test]
    public void Category_MadeHigh()
    {
        Assert.AreEqual(EPokerHandCategory.MadeHigh, PokerHandEvaluator.GetCategory(EPokerHand.FullHouse));
        Assert.AreEqual(EPokerHandCategory.MadeHigh, PokerHandEvaluator.GetCategory(EPokerHand.Flush));
        Assert.AreEqual(EPokerHandCategory.MadeHigh, PokerHandEvaluator.GetCategory(EPokerHand.Mountain));
    }

    [Test]
    public void Category_MadeLow()
    {
        Assert.AreEqual(EPokerHandCategory.MadeLow, PokerHandEvaluator.GetCategory(EPokerHand.BackStraight));
        Assert.AreEqual(EPokerHandCategory.MadeLow, PokerHandEvaluator.GetCategory(EPokerHand.Straight));
        Assert.AreEqual(EPokerHandCategory.MadeLow, PokerHandEvaluator.GetCategory(EPokerHand.Triple));
    }

    [Test]
    public void Category_Pair()
    {
        Assert.AreEqual(EPokerHandCategory.Pair, PokerHandEvaluator.GetCategory(EPokerHand.TwoPair));
        Assert.AreEqual(EPokerHandCategory.Pair, PokerHandEvaluator.GetCategory(EPokerHand.OnePair));
    }

    [Test]
    public void Category_NoMade()
    {
        Assert.AreEqual(EPokerHandCategory.NoMade, PokerHandEvaluator.GetCategory(EPokerHand.Top));
    }
}
