using System;
using System.Collections.Generic;
using System.Text;

namespace mission2assignment
{
    internal class DiceRoll
    {
        private int numrolls;

        public DiceRoll(int rolls)
        {
            numrolls = rolls;
        }

        public int[] RollDice()
        {
            int[] returnarray = new int[numrolls];
            

            for (int i = 0; i < numrolls; i++)
            {


                int die1 = Random.Shared.Next(1, 7);
                //Console.WriteLine("Die 1 of roll " + (i+1) + ": " + die1);
                int die2 = Random.Shared.Next(1, 7);
                //Console.WriteLine("Die 2 of roll " + (i + 1) + ": " + die2);
                int total = die1 + die2;
                returnarray[i] = total;
            }
            return returnarray;
        }



    }
}
