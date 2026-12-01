using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Encapsulation.Day6_static_Non_static
{
    internal class Student1
    {
        static Student1()
        {
            Console.WriteLine("Static constructor is called.");
        }
        Student1()
        {
            Console.WriteLine("Non-static constructor is called.");
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Main method is called.");
            Student1 s1 = new Student1();
            Student1 s2 = new Student1();
        }
    }
}
