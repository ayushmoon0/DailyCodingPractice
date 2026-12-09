using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.ConstructorOverloading.File1
{
    internal class RectangleApp
    {
        static void Main(string[] args)
        {
            Reactangle r1 = new Reactangle();
            Console.WriteLine("R1 Area ==>\n----------");
            r1.CalculateArea();
            Reactangle r2 = new Reactangle(5);
            Console.WriteLine("R2 Area ==>\n----------");
            r2.CalculateArea();
            Reactangle r3 = new Reactangle(4,6);
            Console.WriteLine("R3 Area ==>\n----------");
            r3.CalculateArea();
        }
    }
    class Reactangle
    {
        double length;
        double width;
        public Reactangle()
        {
            length = 1;
            width = 1;
        }
        public Reactangle(double len)
        {
            length = len;
            width = len;
        }
        public Reactangle(double length, double width)
        {
            this.length = length;
            this.width = width;
        }
        public void CalculateArea()
        {
            double area = length * width;
            Console.WriteLine($"Area is:  {area}\n");
        }
    }
}
