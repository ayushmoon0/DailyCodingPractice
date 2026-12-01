using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Methods.Day1
{
    internal class EvenOdd
    {
        string CheckEvenOdd(int a)
        {
            Console.WriteLine("Enter a value:");
            a = int.Parse(Console.ReadLine());
            if(a%2==0)
            {
                return "Even";
            }
            else
            {
                return "Odd";
            }
        }
        static void Main(string[] args)
        {
            EvenOdd obj = new EvenOdd();
            Console.WriteLine(obj.CheckEvenOdd(7));
            Console.WriteLine(obj.CheckEvenOdd(6));
        }
    }
}
