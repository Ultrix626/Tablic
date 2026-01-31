using System;
using System.Collections.Generic;
using System.Net.Security;
using Tablic.Core.Domain;

namespace Tablic.Core.Gameplay
{
    public class Deck
    {
        private readonly List<Card> DeckCards;


        public Deck()
        {
            DeckCards = new List<Card>();

            foreach (Suit suit in Enum.GetValues(typeof(Suit)))
            {
                foreach (Rank rank in Enum.GetValues(typeof(Rank)))
                {
                    DeckCards.Add(new Card(suit, rank));
                }
            }
        }
    }
}
