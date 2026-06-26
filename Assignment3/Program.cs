using System.Numerics;
using static Assignment3.IntergerCounter;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] integers = { -1, 2, 4, 6, 9, };


            IntergerCounter counter = new IntergerCounter();

            counterResults results = counter.CountPositivesAndNegatives(integers);






            Console.WriteLine($"Total positive: {results.positive}");
            Console.WriteLine($"Total negetive: {results.negetive}");

        }
    }
}
