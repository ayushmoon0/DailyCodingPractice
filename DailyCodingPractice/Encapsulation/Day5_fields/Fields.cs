using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Encapsulation.Day5_fields
{
    internal class Fields
    {
        static int y = 200;
        const float PI = 3.14f;

        static void Main(string[] args)
        {
            Console.WriteLine("Static field y is: " + y);
            Console.WriteLine("Constant field pi is: " + PI);
            y = 500;
            //PI = 1.25f;
            Console.WriteLine("Modified static field y is: "+y);
        }
    }
}
