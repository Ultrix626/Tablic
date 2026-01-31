using Tablic.Core.Domain;
using Tablic.Core.Gameplay;


namespace Tablic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Player> players = new List<Player>
            {
                new Player("Player"),
                new Player("Istvan"),
                new Player("Marko"),
                new Player("Fritz")
            };

            Game game = new Game(players);
            game.Start();



            //  TEST Eq.

            //  PLAYER :    Write down name of current turn player
            /*
            Console.WriteLine("\n\nTurn order test:");
            for(int i = 0; i < 12; i++)
            {
                Console.WriteLine($"Current player: {game.CurrentPlayer.Name}");
                game.AdvanceTurn();
            }
            */

            //  PLAYER :    Write down all cards from players
            /*
            foreach (Player player in players)
            {
                Console.WriteLine($"\n\n{player.Name} holds:");

                foreach(Card card in player.Hand)
                {
                    Console.WriteLine(card);
                }
            }
            */

            //  TABLE : Write down all cards on the table
            /*
            Console.WriteLine($"\n\nTable Pot:");
            foreach (Card card in game.CurrentTableCards)
            {
                Console.WriteLine(card);
            }
            Console.WriteLine("\n\n\n\n TEST:  Game started without errors");
            */

        }
    }
}
