using Tablic.Core.Domain;

namespace Tablic.Core.Gameplay
{
    public class Game
    {
        private readonly Deck _deck;
        private readonly Table _table;
        private readonly List<Player> _players;

        public Game (List<Player> players)
        {
            _players = players;
            _deck = new Deck ();
            _table = new Table ();
        }

        public void Start()
        {
            _deck.Shuffle();
            DealInitialCards();
        }

        private void DealInitialCards()
        {
            for (int i = 0; i < 6; i++)
            {
                foreach (Player player in _players)
                {
                    Card card = _deck.Draw();
                    player.ReceiveCard(card);
                }
            }

            for (int i = 0;i < 4; i++)
            {
                _table.AddCard(_deck.Draw());
            }
        }

        //  TEST Eq.

        public IReadOnlyList<Card> CurrentTableCards => _table.Cards;

    }
}
