using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Methods.Day1
{
    internal class Factorial
    {
        int FindFactorial(int num)
        {
            int fact = 1;
            if (num == 0 || num == 1)
                return fact;
            else
            {
                for (int i = 1; i <= num; i++)
                {
                    fact *= i;
                }
                return fact;
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a num: ");
            int val = int.Parse(Console.ReadLine());
            Factorial obj = new Factorial();

            Console.WriteLine($"Factorial of {val} = {obj.FindFactorial(val)}");
            Console.ReadLine();
        }
    }
}
