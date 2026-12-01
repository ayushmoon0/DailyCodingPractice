using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Encapsulation.Day4_static
{
    internal class Circle
    {
        static double PI;
        double rad;
        static void Main(string[] args)
        {
            PI = 3.14;
            Circle c1 = new Circle();
            c1.rad = 2;
            Circle c2 = new Circle();
            c2.rad = 5;
            Circle c3 = new Circle();
            c3.rad = 7;
            Console.WriteLine("Area of Circle 1 :"+(PI*c1.rad*c1.rad));
            Console.WriteLine("Area of Circle 2 :"+(PI*c2.rad*c2.rad));
            Console.WriteLine("Area of Circle 3 :"+(PI*c3.rad*c3.rad));
        }
    }
}
