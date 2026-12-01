using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Methods.Day3_Instances
{
    internal class Prog8
    {

        static void Main(string[] args)
        {
            Prog8 f1 = new Prog8();
            Prog8 f2 = new Prog8();
            Prog8 f3 = f1;
            Console.WriteLine(Object.ReferenceEquals(f1, f2));
            Console.WriteLine(Object.ReferenceEquals(f1, f3));
        }
    }
}
