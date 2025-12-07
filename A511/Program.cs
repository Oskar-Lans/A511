using System;
namespace A511Median
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] tal = { 61, 51414, -1321, 312345, 61123, -56223, 5601};
            int median = 0;
            int posfv = 0;
            for(int i  = 0; i < tal.GetLength(0); i++)
            {
                for (int j = 0;  j < tal.GetLength(0); j++)
                {
                    if (tal[i] >= tal[j])
                    {
                        posfv++;
                    }
                    else if (tal[i] < tal[j])
                    {
                        posfv--;
                    }
                }
                if (posfv == 1)
                {
                    median = tal[i];
                }
                posfv = 0;
            }
            Console.WriteLine(median);
        }
    }
}