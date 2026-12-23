using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Deconstructor
{
    internal class PointApp
    {
        static void Main(string[] args)
        {
            Point p = new Point(10, 20);
            var (a, b) = p;
            Console.WriteLine($"a => {a}, b=>{b}");
        }
    }
    class Point
    {
        int _x, _y;

        public Point(int x, int y)
        {
            _x = x;
            _y = y;
        }
        public void Deconstruct(out int x, out int y)
        {
            x = _x;
            y = _y;
        }
    }
}
