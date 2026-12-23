using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Propertiess
{
    internal class CircleApp
    {
        static void Main(string[] args)
        {
            Circle c = new Circle();
            Console.WriteLine($"Old radius: {c.radius}");
            Console.WriteLine("Enter radius: ");
            double rad = double.Parse(Console.ReadLine());
            c.radius = rad;
            Console.WriteLine($"New radius: {c.radius}");
        }
    }
    class Circle
    {
        public double radius=12.34;
    }
}
