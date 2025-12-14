using System;
using System.Linq;

namespace Assignment01004
{
    internal class Deck
    {
        private Card[] _cards;

        //Random could be same results, when it's created at the same time.
        //=> static, just use this again for random.
        private static readonly Random _rd = new Random();

        public Deck()
        {
            _cards = InitializeCards();
        }
        private Card[] InitializeCards()
        {
            Card[] cards = new Card[13 * 4];
            for (int i = 1; i <= 13; i++)
            {
                for (int j = 1; j <= 4; j++)
                {
                    cards[i + (j - 1) * 13 - 1] = new Card((Rank)i, (Suit)j);
                }
            }
            return cards;
        }
        public void Shuffle()
        {
            //Fisher-Yates shuffle Algorithm
            for (int i = _cards.Length - 1; i >= 0; i--)
            {
                // Get a random index
                int rd = _rd.Next(i + 1);
                // Switch it with the last component
                (_cards[i], _cards[rd]) = (_cards[rd], _cards[i]);
            }
        }
        public void DealCards(Player[] players, int cardsPerPlayer)
        {
            //Hand reset
            foreach (Player p in players) 
                p.Hand.Clear();

            // Each one card by one player's hand
            int cardIndex = 0;
            for (int i = 0; i < players.Length * cardsPerPlayer; i++)
            {
                int playerIndex = i % players.Length;
                players[playerIndex].Hand.AddCard(_cards[cardIndex]);
                //Console.WriteLine($"{players[playerIndex], -10} get the {_cards[cardIndex], -10}");
                cardIndex++;
            }
        }

    }
}
