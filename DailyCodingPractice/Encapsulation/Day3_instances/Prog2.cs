using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Methods.Day3_Instances
{
    internal class Prog2
    {
        int x = 100;
        static void Main(string[] args)
        {
            Prog2 f1 = new Prog2();
            Prog2 f2 = new Prog2();
            Console.WriteLine("F1 => x="+f1.x);
            Console.WriteLine("F2 => x="+f2.x);
            Console.WriteLine("==============");
            f1.x = 200;
            Console.WriteLine("F1 => x=" + f1.x);
            Console.WriteLine("F2 => x=" + f2.x);
            Console.WriteLine("==============");
            f2.x = 300;
            Console.WriteLine("F1 => x=" + f1.x);
            Console.WriteLine("F2 => x=" + f2.x);
            Console.WriteLine("==============");
        }
    }
}
