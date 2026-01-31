using System.Collections.Generic;
using Tablic.Core.Domain;

namespace Tablic.Core.Gameplay
{
    public class Table
    {
        private readonly List<Card> TableCards;

        public Table() 
        {
            TableCards = new List<Card>();
        }


        public void addCard(Card card)
        {
            TableCards.Add(card);
        }

    }
       
}
