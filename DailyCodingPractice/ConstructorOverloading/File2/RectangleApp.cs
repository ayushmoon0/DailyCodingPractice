using DailyCodingPractice.ConstructorOverloading.File1;
using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.ConstructorOverloading.File2
{
    internal class RectangleApp
    {
        static void Main(string[] args)
        {
            Rectangle r1 = new Rectangle(10, 5);
            Rectangle r2 = new Rectangle(r1);
            Console.WriteLine("Rectangel R1: \n-------------");
            r1.Display();
            Console.WriteLine("Rectangel R2 copied from (R1): \n-------------------------------");
            r2.Display();
        }
    }
    class Rectangle
    {
        double length;
        double breath;

        public Rectangle(double length, double breath)
        {
            this.length = length;
            this.breath = breath;
        }
        public Rectangle(Rectangle r)
        {
            this.length = r.length;
            this.breath = r.breath;
        }
        public double CalculateArea()
        {
            return length * breath;
        }
        public void Display()
        {
            Console.WriteLine($"Length: {length}\nBreadth: {breath}\nArea: {CalculateArea()}\n");
        }
    }
}
