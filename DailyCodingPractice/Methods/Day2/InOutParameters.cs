using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Methods.Day2
{
    internal class InOutParameters
    {
        void Factorial(ref uint num)
        {
            if(num==0 || num==1)
            {
                num= 1;
            }
            else
            {
                uint fact = 1;
                for (uint i = 2; i <= num; i++)
                {
                    fact *= i;
                }
                num = fact;
            }
        }
        static void Main(string[] args)
        {
            uint f = 5;
            Console.WriteLine("Value of f before execution of the method: "+f);
            InOutParameters obj = new InOutParameters();
            obj.Factorial(ref f);
            Console.WriteLine("Value of f after execution of the method: "+f);
        }
    }
}
