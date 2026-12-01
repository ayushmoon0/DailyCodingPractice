using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Methods.Day3_Instances
{
    internal class Prog10
    {
        int x = 100;
        void Change(Prog10 f)
        {
             f.x = 500;
        }
        static void Main(string[] args)
        {
            Prog10 f1 = new Prog10();
            Prog10 f2 = f1;
            Console.WriteLine("F1 => x= " + f1.x);
            f1.Change(f1);
            Console.WriteLine("F1 => x= " + f1.x);
            Console.WriteLine("F2 => x= " + f2.x);

        }
    }
}
