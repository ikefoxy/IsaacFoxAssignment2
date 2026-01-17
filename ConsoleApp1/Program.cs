// See https://aka.ms/new-console-template for more information

using System;

namespace DiceThrowingSimulator
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Welcome to the dice throwing simulator!");

            int rolls = GetPositiveInt("How many dice rolls would you like to simulate? ");

            int[] counts = new DiceRoller().RollDice(rolls);

            Console.WriteLine();
            Console.WriteLine("DICE ROLLING SIMULATION RESULTS");
            Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
            Console.WriteLine($"Total number of rolls = {rolls}.");
            Console.WriteLine();

            for (int sum = 2; sum <= 12; sum++)
            {
                int stars = (int)Math.Round(counts[sum] * 100.0 / rolls, MidpointRounding.AwayFromZero);
                Console.WriteLine($"{sum}: {new string('*', stars)}");
            }

            Console.WriteLine();
            Console.WriteLine("Thank you for using the dice throwing simulator. Goodbye!");
        }

        private static int GetPositiveInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
                    return value;

                Console.WriteLine("Please enter a valid positive whole number.");
            }
        }
    }
}
