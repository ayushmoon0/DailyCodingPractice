using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.OperatorOverloading
{
    internal class Point
    {
        int x, y;

        public Point(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
        public static Point operator +(Point p1, Point p2)
        {
            Point p = new Point(p1.x+p2.x,p1.y+p2.y);
            return p;
        }
        public override string ToString()
        {
            return $"({x}, {y})";
        }
    }
    class PointApp
    {
        static void Main(string[] args)
        {
            Point p1 = new Point(3, 4);
            Point p2 = new Point(3, 4);
            Console.WriteLine("Point-1 =>\n----------");
            Console.WriteLine(p1);
            Console.WriteLine("\nPoint-2 =>\n----------");
            Console.WriteLine(p2);
            Console.WriteLine("\nResult Point =>\n------------");
            Point result = p1 + p2;
            Console.WriteLine(result);

        }
    }
}
