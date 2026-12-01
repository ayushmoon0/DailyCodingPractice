using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Methods.Day1
{
    internal class ValRetPar
    {
        String Test4(String str)
        {
            str = str.ToUpper();
            return str;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Value returning method with parameters..!");
            ValRetPar obj = new ValRetPar();
            String s2 = obj.Test4("hello india");
            Console.WriteLine(s2);
        }
    }
}
