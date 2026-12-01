using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Encapsulation.Day6_static_Non_static
{
    internal class MathHelper
    {
        static MathHelper()
        {
            Console.WriteLine("Static constructor of MathHelper is called.");
        }
        static int Square(int n)
        {
            return n * n;
        }
        static int Cube(int n)
        {
            return n * n * n;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Main method is called.");
            Console.WriteLine("Square of 5: "+Square(5));
            Console.WriteLine("Cube of 5: "+Cube(5));
        }
    }
}
