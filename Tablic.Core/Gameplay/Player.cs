using Tablic.Core.Domain;

namespace Tablic.Core.Gameplay
{
    public class Player
    {
        public string Name { get; }
        private readonly List<Card> _hand;

        public Player(string name)
        {
            Name = name;
            _hand = new List<Card>();
        }

        public void ReceiveCard(Card card)
        {
            _hand.Add(card);
        }



        // TEST Eq.

        public IReadOnlyList<Card> Hand => _hand;
    }
}
