using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Encapsulation.Day6_static_Non_static
{
    internal class Company
    {
        static Company()
        {
            Console.WriteLine("Static constructor is executed.");
        }
        Company()
        {
            Console.WriteLine("Non-static constructor is executed.");
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Main method is started.");
            Console.WriteLine("No object is created, so the non-static constructor is not called.");
        }
    }
}
