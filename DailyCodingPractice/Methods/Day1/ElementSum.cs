using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Methods.Day1
{
    internal class ElementSum
    {
        public int SumOfTen()
        {
            int sum = 0;
            for (int i = 1; i <= 10; i++)
            {
                sum += i;
            }
            return sum;
        }
        static void Main(string[] args)
        {
            ElementSum obj = new ElementSum();
            Console.WriteLine("Sum of Ten Elements = "+obj.SumOfTen());
        }
    }
}
