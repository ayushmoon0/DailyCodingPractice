using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Methods.Day3_Instances
{
    internal class Prog6
    {
        int x = 100;
        static void Main(string[] args)
        {
            Prog6 f1 = new Prog6();
            Prog6 f2 = f1;
            f1 = null;
            Console.WriteLine("F2 => x= " + f2.x);
            try
            {
                Console.WriteLine("F1 => x= "+f1.x);
            }
            catch (Exception ex)
            {
                Console.WriteLine("f1 cannot access memory");
            }
        }
    }
}
