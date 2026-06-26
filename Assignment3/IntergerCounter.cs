using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment3
{
    internal class IntergerCounter


    {
        public class counterResults()
        {
            public int positive = 0;
            public int negetive = 0;
        }

        public counterResults CountPositivesAndNegatives(int[] array)
        {
            counterResults result = new counterResults();

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] > 0)
                {
                    result.positive++;
                }
                else
                {
                    result.negetive++;
                }
            }

            return result;
        }
    }


}

