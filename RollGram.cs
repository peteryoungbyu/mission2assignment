//This class does all the work. Takes in the number of rolls from the user, passes those to the diceroll class, and then creates the histogram using
//the array that was returned.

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
            //Introduction to the game, takes in the number of rolls
            Console.Write("Welcome to a pretty dang good and very advanced dice rolling game. Here are the rules: " +
                "\njust tell me how many times to roll these here dice and then we're in business");
            Console.Write("\nHow many times should we roll the 2 dice?: ");
            string input = Console.ReadLine();
            int number = int.Parse(input);

            //Creates instance of diceroll, passes in the number of rolls to the constructor, and then runs the RollDice method which returns the array.
            DiceRoll dr = new DiceRoll(number);
            int[] results = dr.RollDice();
            
            //Creates dictionary of integers
            Dictionary<int, int> frequencies = new Dictionary<int, int>();

            //This loop adds together total number of each result
            foreach (int total in results)
            {

                //If the key for that result already exists, just add one to its value
                if (frequencies.ContainsKey(total))
                {
                    frequencies[total]++;
                }

                //If it doesn't, add the key and set its value to 1
                else
                {
                    frequencies[total] = 1;
                }
            }

            Console.WriteLine("\nOk nice they are all rolled (virtual dice of course). Here is a lil fun histogram that show the results (each '*' is" +
                " 1% of the total rolls):");

            //This for loop runs on each result in the dictionary, adding an asterisk for each 1% of total rolls that the result was gotten.
            //It runs in order of lowest to highest (the order by)
            foreach (var kvp in frequencies.OrderBy(k => k.Key))
            {
                int count = kvp.Value;
                //This is where the magic happens. The count (from the value of the key) is divided by the total number of rolls, multiplied by 100
                //to get to a percent, and rounded. This asterisks count is the number of stars on each result
                int asterisksCount = (int)Math.Round((double)count / number * 100);
                //This creates a string and adds a star for however many asterisks there should be for that result
                string stars = new string('*', asterisksCount);

                // Writes the result and then the number of stars for it. Includes formatting so single-digit keys align
                if (kvp.Key < 10)
                    Console.WriteLine($"{kvp.Key}:  {stars}");
                else
                    Console.WriteLine($"{kvp.Key}: {stars}");
            }
            Console.WriteLine("\nOk bye hope u had the time of your life!");
        }
    }
}
