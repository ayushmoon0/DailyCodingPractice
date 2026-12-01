using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Assignment1
{
    internal class PrimeAfter50
    {
        static void Main(string[] args)
        {
            for (int i = 2; i <= 100; i++)
            {
                int c = 0;
                for (int j = 1; j <= i; j++)
                {
                    if(i%j==0 && i>50)
                    {
                        c++;
                    }
                }
                if(c==2)
                {
                    Console.WriteLine($"First Prime Number after 50: {i}");
                    break;
                }
            }
            Console.ReadLine();
        }
    }
}
