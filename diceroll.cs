//This class just simulates the actual rolling of the dice. The number of rolls gets passed in from the other class.

using System;
using System.Collections.Generic;
using System.Text;

namespace mission2assignment
{
    internal class DiceRoll
    {
        private int numrolls;

        //Constructor takes in number of rolls
        public DiceRoll(int rolls)
        {
            numrolls = rolls;
        }

        public int[] RollDice()
        {
            //Creates an array of size numrolls
            int[] returnarray = new int[numrolls];
            
            //Rolls the dice the number of times the user said
            for (int i = 0; i < numrolls; i++)
            {

                //Simulates rolls and adds them to the array at position of the index we are on
                int die1 = Random.Shared.Next(1, 7);
                int die2 = Random.Shared.Next(1, 7);
                int total = die1 + die2;
                returnarray[i] = total;
            }
            return returnarray;
        }



    }
}
