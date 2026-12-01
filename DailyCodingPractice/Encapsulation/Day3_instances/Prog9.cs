using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Methods.Day3_Instances
{
    internal class Prog9
    {
        int x = 100;
        static void Main(string[] args)
        {
            Prog9 f;
            f = null;
            
            Console.WriteLine((f==null));
            f = new Prog9();
            Console.WriteLine((f==null));
            Console.WriteLine(f.x);
        }
    }
}
