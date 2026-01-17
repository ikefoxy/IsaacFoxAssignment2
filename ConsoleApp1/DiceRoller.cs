using System;

namespace DiceThrowingSimulator
{
    public class DiceRoller
    {
        private readonly Random _rng = new Random();

        // Returns counts where index 2..12 represents the # of times that sum occurred
        public int[] RollDice(int rollCount)
        {
            int[] counts = new int[13]; // 0..12, we use 2..12

            for (int i = 0; i < rollCount; i++)
            {
                int die1 = _rng.Next(1, 7); // 1-6
                int die2 = _rng.Next(1, 7); // 1-6
                counts[die1 + die2]++;
            }

            return counts;
        }
    }
}