using Tablic.Core.Domain;

namespace Tablic.Core.Gameplay
{
    public class Table
    {
        private readonly List<Card> _cards;

        public Table() 
        {
            _cards = new List<Card>();
        }

        public IReadOnlyList<Card> Cards => _cards;

        public void AddCard(Card card)
        {
            _cards.Add(card);
        }

        //  TEST Eq.

    }
       
}
