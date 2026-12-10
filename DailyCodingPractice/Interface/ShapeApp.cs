using DailyCodingPractice.ConstructorOverloading.File1;
using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Interface
{
    internal class ShapeApp
    {
        static void Main(string[] args)
        {
            Shape sh;
            Console.WriteLine("Enter length and breadth of Rectangle: ");
            double  length = double.Parse(Console.ReadLine());
            double breadth = double.Parse(Console.ReadLine());
            sh = new Rectangle(length, breadth);
            Console.WriteLine("Area of Rectangle: " + sh.Area()) ;
            Console.WriteLine("Enter circle radius: ");
            double rad = double.Parse(Console.ReadLine());
            sh= new Circle(rad);
            Console.WriteLine("Area of Circle: " + sh.Area()) ;
        }
    }
    abstract class Shape
    {
        public const float PI = 3.14f;
        public abstract double Area();
    }
    class Circle : Shape
    {
        double radius;
        public Circle(double radius)
        {
            this.radius = radius;
        }
        public override double Area()
        {
            return PI * radius * radius;
        }
    }
    class Rectangle : Shape
    {
        double length;
        double breadth;
        public Rectangle(double length, double breadth)
        {
            this.length = length;
            this.breadth = breadth;
        }
        public override double Area()
        {
            return length * breadth;
        }
    }
}

