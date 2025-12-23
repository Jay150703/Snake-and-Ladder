using System;
using System.Numerics;

namespace SnakeAndLadder
{
    class Program
    {
        static void Main(string[] args)
        {
            Game game = new Game();

            // Single Player
            Player player = new Player();
            game.StartGame(player);
            game.PlaySinglePlayer(player);

            Console.WriteLine("\n--- Two Player Game ---\n");

            // Two Players
            Player p1 = new Player();
            Player p2 = new Player();
            game.PlayTwoPlayers(p1, p2);

            Console.ReadLine();
        }
    }
}
