using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Assignment1
{
    internal class DisplaySum
    {
        static void Main(string[] args)
        {
            int val = 0;
            int sum = 0;
            while (true)
            {
                Console.WriteLine("Enter a value to Add..:");
                val = int.Parse(Console.ReadLine());
                if(val==0)
                {
                    continue;
                }
                if(val<0)
                {
                    break;
                }
                sum += val;
            }
            Console.WriteLine("Total Sum = "+sum);
        }
    }
}
