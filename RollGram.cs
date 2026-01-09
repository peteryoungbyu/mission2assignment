using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace mission2assignment
{
    internal class RollGram
    {

        public static void CreateHistogram()
        {
            Console.Write("Welcome to a pretty dang good and very advanced dice rolling game. Here are the rules: " +
                "\njust tell me how many times to roll these here dice and then we're in business");
            Console.Write("\nHow many times should we roll the 2 dice?: ");
            string input = Console.ReadLine();
            int number = int.Parse(input);
            DiceRoll dr = new DiceRoll(number);
            int[] results = dr.RollDice();
            //Console.WriteLine("Results: " + string.Join(", ", results));

            Dictionary<int, int> frequencies = new Dictionary<int, int>();

            foreach (int total in results)
            {
                if (frequencies.ContainsKey(total))
                {
                    // key exists → increment count
                    frequencies[total]++;
                }
                else
                {
                    // key doesn't exist → create with value 1
                    frequencies[total] = 1;
                }
            }

            Console.WriteLine("\nOk nice they are all rolled (virtual dice of course). Here is a lil fun histogram that show the results (each '*' is" +
                " 1% of the total rolls):");
            foreach (var kvp in frequencies.OrderBy(k => k.Key))
            {
                int count = kvp.Value;
                int asterisksCount = (int)Math.Round((double)count / number * 100);
                string stars = new string('*', asterisksCount);

                // formatting so single-digit keys align
                if (kvp.Key < 10)
                    Console.WriteLine($"{kvp.Key}:  {stars}");
                else
                    Console.WriteLine($"{kvp.Key}: {stars}");
            }
            Console.WriteLine("\nOk bye hope u had the time of your life!");
        }
    }
}
