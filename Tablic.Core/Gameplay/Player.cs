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

        public Card PlayCard(int index)
        {
            if (index < 0 || index >= _hand.Count)
                throw new ArgumentOutOfRangeException(nameof(index), "Invalid card indedx");

            Card card = _hand[index];
            _hand.RemoveAt(index);
            return card;
        }


        // TEST Eq.

        public IReadOnlyList<Card> Hand => _hand;
    }
}
