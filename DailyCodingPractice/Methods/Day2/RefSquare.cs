using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Methods.Day2
{
    internal class RefSquare
    {
        void Square(ref int num)
        {
            num *= num;
        }
        static void Main(string[] args)
        {
            int num = 7;
            Console.WriteLine("Value before method call: "+num);
            RefSquare obj = new RefSquare();
            obj.Square(ref num);
            Console.WriteLine("Value after method call: "+num);
        }
    }
}
