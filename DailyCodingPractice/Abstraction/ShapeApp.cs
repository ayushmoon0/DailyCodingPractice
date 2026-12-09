using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Abstraction
{
    internal class ShapeApp
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Shape (circle/rectangle):");
            string shape = Console.ReadLine();

            if (shape == "circle")
            {
                Console.WriteLine("For Circle =>\n--------------");
                Console.WriteLine("Enter the radius: ");
                int r = int.Parse(Console.ReadLine());
                Circle c = new Circle(r);
                Console.WriteLine("Area of Circle: " + c.CalculateArea());
            }
            else if (shape == "rectangle")
            {
                Console.WriteLine("For Rectangle =>\n--------------");
                Console.WriteLine("Enter the length & height: ");
                double l = double.Parse(Console.ReadLine());
                double h = double.Parse(Console.ReadLine());
                Rectangle r = new Rectangle(l, h);
                Console.WriteLine("Area of Rectangle: " + r.CalculateArea());
            }
            else
            {
                Console.WriteLine("Invalid Choice!!");
            }
        }
    }
    abstract class Shape
    {
        public double length, height;
        public const float PI = 3.14f;
        public abstract double CalculateArea();
    }
    class Circle : Shape
    {
        double radius;

        public Circle(double radius)
        {
            this.radius = radius;
        }
        public override double CalculateArea()
        {
            return PI * radius * radius;
        }
    }
    class Rectangle : Shape
    {

        public Rectangle(double l, double h)
        {
            length = l;
            height = h;
        }

        public override double CalculateArea()
        {
            return length * height;
        }
    }
}
