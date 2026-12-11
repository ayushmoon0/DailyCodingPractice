using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Interface
{
    internal class ShapeApp1
    {
        static void Main(string[] args)
        {
            Shape1 sh = new Rectangle1(5, 4);
            sh.CalculateArea();
        }
    }
    interface Shape1
    {
        void CalculateArea();
    }
    class Rectangle1 : Shape1
    {
        int length;
        int width;
        public Rectangle1(int length, int width)
        {
            this.length = length;
            this.width = width;
        }
        public void CalculateArea()
        {
            Console.WriteLine($"Rectangle Area: {length*width}");
        }
    }
}
