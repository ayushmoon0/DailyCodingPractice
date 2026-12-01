using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Methods.Day1
{
    internal class LargestNum
    {
        int Largest(int a, int b)
        {
            if (a < b)
            {
                return b;
            }
            else
            {
                return a;
            }
        }
        static void Main(string[] args)
        {
            LargestNum obj = new LargestNum();
            Console.WriteLine($"Largest Num: {obj.Largest(7, 4)}");
            Console.ReadLine();
        }
    }
}
