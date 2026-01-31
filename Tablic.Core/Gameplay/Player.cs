using System.Collections.Generic;
using Tablic.Core.Domain;

namespace Tablic.Core.Gameplay
{
    public class Player
    {
        public string Name { get; }
        private readonly List<Card> Hand;

        public Player(string name)
        {
            Name = name;
            Hand = new List<Card>();
        }
    }
}
