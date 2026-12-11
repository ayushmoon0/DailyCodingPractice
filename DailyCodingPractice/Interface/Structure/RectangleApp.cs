using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Interface.Structure
{
    internal class RectangleApp
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter length of Rectangle: ");
            double length = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter width of Rectangle: ");
            double width = double.Parse(Console.ReadLine());
            Rectangle r = new Rectangle(length, width);
            r.DisplayArea();
        }
    }
    struct Rectangle
    {
        public double length;
        public double width;

        public Rectangle(double length, double width)
        {
            this.length = length;
            this.width = width;
        }

        public void DisplayArea()
        {
            Console.WriteLine($"Rectangle Area: {length*width}");
        }
    }
}
