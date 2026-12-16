using System;
using System.Collections.Generic;
using System.Text;

namespace Q1_PublicMember.AccessModifier
{
    internal class CalculatorApp
    {
        static void Main(string[] args)
        {
            Calculator cal = new Calculator();
            cal.Calculate(10, 20);
            //cal.Add(10, 20);        //Inaccessible due to its protection level
        }
    }
    class Calculator
    {
        int Add(int a, int b)
        {
            return a + b;
        }
        public void Calculate(int a, int b)
        {
            Console.WriteLine($"Addition: {Add(a,b)}");
        }
    }
}
