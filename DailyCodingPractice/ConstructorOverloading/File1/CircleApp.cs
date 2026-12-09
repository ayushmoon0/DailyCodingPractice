using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.ConstructorOverloading.File1
{
    internal class CircleApp
    {
        static void Main(string[] args)
        {
            Circle c1 = new Circle();
            Console.WriteLine("C1 Details =>\n----------");
            c1.DisplayDetails();
            Circle c2 = new Circle(2);
            Console.WriteLine("C2 Details =>\n----------");
            c2.DisplayDetails();
            Circle c3 = new Circle("Red");
            Console.WriteLine("C3 Details =>\n----------");
            c3.DisplayDetails();
            Circle c4 = new Circle(2,"Red");
            Console.WriteLine("C4 Details =>\n----------");
            c4.DisplayDetails();
        }
    }
    class Circle
    {
        double radius;
        string color;

        public Circle()
        {
        }

        public Circle(double radius)
        {
            this.radius = radius;
        }

        public Circle(string color)
        {
            this.color = color;
        }
        public Circle(double radius, string color) : this(radius)
        {
            this.color = color;
        }
        public void DisplayDetails()
        {
            double area = 3.14 * radius * radius;
            Console.WriteLine($"Radius: {radius}, Color: {color}, Area: {area}\n");
        }
    }
}
