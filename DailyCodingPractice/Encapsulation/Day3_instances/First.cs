using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Methods.Day3_Instances
{
    internal class First
    {
        int x = 100;
        static void Main(string[] args)
        {
            First f1 = new First();
            First f2 = new First();
            Console.WriteLine("F1 => x= "+f1.x);
            Console.WriteLine("F2 => x= "+f2.x);
        }
    }
}
