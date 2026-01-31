using System.Collections.Generic;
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

    }
}
