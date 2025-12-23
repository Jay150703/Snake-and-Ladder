using System;

namespace SnakeAndLadder
{
    public class Dice
    {
        private Random random = new Random();

        public int Roll()
        {
            return random.Next(1, 7); // 1 to 6
        }
    }
}
