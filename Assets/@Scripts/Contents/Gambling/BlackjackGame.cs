using System.Collections.Generic;
using UnityEngine;
using static Define;

/// <summary>
/// 블랙잭 게임. 기획서: 21 초과 패배, 딜러는 16 이하면 무조건 힛, 17 이상이면 스테이.
/// </summary>
public class BlackjackGame : IGamblingGame
{
    public EGamblingState State { get; private set; }

    Deck _deck = new Deck();
    public List<Card> PlayerHand { get; } = new List<Card>();
    public List<Card> DealerHand { get; } = new List<Card>();
    public long Bet { get; private set; }

    public void Setup(long bet) { Bet = bet; }

    public void OnEnter()
    {
        _deck.Reset();
        _deck.Shuffle();

        PlayerHand.Clear();
        DealerHand.Clear();
        for (int i = 0; i < 2; i++)
        {
            PlayerHand.Add(_deck.Draw());
            DealerHand.Add(_deck.Draw());
        }
        DealerHand[0] = SetOpen(DealerHand[0], false); // 딜러 1장 가림
        State = EGamblingState.Betting;
    }

    public void OnUpdate() { }

    public void OnExit() { State = EGamblingState.Closed; }

    public EBlackjackAction Hit()
    {
        PlayerHand.Add(_deck.Draw());
        if (Score(PlayerHand) > BLACKJACK_TARGET)
        {
            Settle(playerBust: true);
            return EBlackjackAction.Bust;
        }
        return EBlackjackAction.Hit;
    }

    public void Stay()
    {
        // 딜러 16 이하면 무조건 힛
        while (Score(DealerHand) <= BLACKJACK_DEALER_HIT_LIMIT)
            DealerHand.Add(_deck.Draw());

        Settle(false);
    }

    void Settle(bool playerBust)
    {
        State = EGamblingState.Settle;
        int playerScore = Score(PlayerHand);
        int dealerScore = Score(DealerHand);

        long payout = 0;
        if (playerBust)               payout = -Bet;
        else if (dealerScore > BLACKJACK_TARGET) payout = Bet;
        else if (playerScore > dealerScore)      payout = (playerScore == BLACKJACK_TARGET && PlayerHand.Count == 2) ? Bet * 2 : Bet;
        else if (playerScore < dealerScore)      payout = -Bet;

        Managers.Game.AddMoney(payout);
        Managers.Event.Raise(EEventType.GamblingStateChanged);
    }

    public static int Score(IList<Card> hand)
    {
        int total = 0; int aceCount = 0;
        foreach (var c in hand)
        {
            int v;
            switch (c.Rank)
            {
                case ECardRank.Ace:   v = 11; aceCount++; break;
                case ECardRank.Jack:
                case ECardRank.Queen:
                case ECardRank.King:  v = 10; break;
                default:              v = (int)c.Rank; break;
            }
            total += v;
        }
        // A를 11→1로 강등
        while (total > BLACKJACK_TARGET && aceCount > 0)
        {
            total -= 10;
            aceCount--;
        }
        return total;
    }

    static Card SetOpen(Card c, bool open)
    {
        c.IsOpen = open;
        return c;
    }
}
