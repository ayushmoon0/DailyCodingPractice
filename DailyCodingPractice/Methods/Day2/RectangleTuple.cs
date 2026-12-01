using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Methods.Day2
{
    internal class RectangleTuple
    {
        (double, double)GetAreaPerimeter(double length, double width)
        {
            double area = length * width;
            double perimeter = 2 * (length + width);
            return (area, perimeter);
        }
        static void Main(string[] args)
        {
            RectangleTuple obj = new RectangleTuple();
            (double area, double perimeter) = obj.GetAreaPerimeter(10, 5);
            Console.WriteLine("Area: "+area);
            Console.WriteLine("Perimeter: "+perimeter);
        }
    }
}
