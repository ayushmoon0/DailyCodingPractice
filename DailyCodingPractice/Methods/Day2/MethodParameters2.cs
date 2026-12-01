using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Methods.Day2
{
    internal class MethodParameters2
    {
        void AddNums(int x, int y=50, int z=25)
        {
            Console.WriteLine($"Sum of given 3 no's is: {x+y+z}") ;
        }
        static void Main(string[] args)
        {
            MethodParameters2 obj = new MethodParameters2();
            obj.AddNums(100);
            obj.AddNums(100, 100);
            obj.AddNums(x: 100, z: 100);
            obj.AddNums(100, 100, 100);
        }
    }
}
