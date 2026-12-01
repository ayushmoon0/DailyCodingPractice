using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Encapsulation.Day6_static_Non_static
{
    internal class Rectangle
    {
        int length, width;
        static int sides=4;
        static void CalculateArea()
        {
            Rectangle r1 = new Rectangle();
            Console.WriteLine("Enter the length: ");
            r1.length = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Enter the width: ");
            r1.width = int.Parse(Console.ReadLine());
            Console.WriteLine("Area of Reactangle: "+(r1.length*r1.width));
        }
        void DisplaySides()
        {
            Console.WriteLine("Number of Sides: "+sides);
        }
        static void Main(string[] args)
        {
            CalculateArea();
            new Rectangle().DisplaySides();
        }
    }
}
