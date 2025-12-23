using System;
using System.Numerics;

namespace SnakeAndLadder
{
    public class Game
    {
        private const int NO_PLAY = 0;
        private const int LADDER = 1;
        private const int SNAKE = 2;

        private Dice dice = new Dice();

        // UC1
        public void StartGame(Player player)
        {
            Console.WriteLine("UC1: Player starts at position " + player.Position);
        }

        // UC2
        private int RollDie()
        {
            return dice.Roll();
        }

        // UC3–UC6 (Single Player)
        public void PlaySinglePlayer(Player player)
        {
            int diceCount = 0;

            while (player.Position != 100)
            {
                int die = RollDie();
                int option = new Random().Next(0, 3);
                diceCount++;

                if (option == LADDER && player.Position + die <= 100)
                {
                    player.Position += die;
                }
                else if (option == SNAKE)
                {
                    player.Position -= die;
                    if (player.Position < 0)
                        player.Position = 0;
                }

                Console.WriteLine($"Dice: {die}, Position: {player.Position}");
            }

            Console.WriteLine("UC6: Total dice rolls = " + diceCount);
        }

        // UC7
        public void PlayTwoPlayers(Player p1, Player p2)
        {
            bool playerOneTurn = true;

            while (p1.Position != 100 && p2.Position != 100)
            {
                int die = RollDie();
                int option = new Random().Next(0, 3);

                Player current = playerOneTurn ? p1 : p2;

                if (option == LADDER && current.Position + die <= 100)
                {
                    current.Position += die;
                    Console.WriteLine("Ladder! Same player plays again");
                }
                else if (option == SNAKE)
                {
                    current.Position -= die;
                    if (current.Position < 0)
                        current.Position = 0;
                    playerOneTurn = !playerOneTurn;
                }
                else
                {
                    playerOneTurn = !playerOneTurn;
                }

                Console.WriteLine($"P1: {p1.Position}, P2: {p2.Position}");
            }

            Console.WriteLine(p1.Position == 100 ? "Player 1 Wins!" : "Player 2 Wins!");
        }
    }
}
