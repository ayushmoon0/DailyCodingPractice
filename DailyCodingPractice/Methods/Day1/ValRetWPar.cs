using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Methods.Day1
{
    internal class ValRetWPar
    {
    string Test3()
    {
        Console.WriteLine("Value Returning Method without Parameters..");
            string str = "hello world";
                return str.ToUpper();
    }
        static void Main(string[] args)
        {
            ValRetWPar obj = new ValRetWPar();
            Console.WriteLine(obj.Test3());
        }
    }
}
