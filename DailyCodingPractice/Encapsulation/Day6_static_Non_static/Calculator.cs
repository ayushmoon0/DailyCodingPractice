using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Encapsulation.Day6_static_Non_static
{
    internal class Calculator
    {
        public int val1, val2;
        public Calculator(int val1, int val2)
        {
            this.val1 = val1;
            this.val2 = val2;
        }
        void Add()
        {
            Console.WriteLine("Sum: "+(val1+val2));
        }
        static void Sub()
        {
            Calculator c2 = new Calculator(20,10);
            Console.WriteLine("Difference: "+(c2.val1-c2.val2));
        }
        static void Main(string[] args)
        {
            Calculator c1 = new Calculator(20, 10);
            //Calculator.Add();
            //c1.Sub();
            //Reason: Static memeber can't be called by the instance and non-static memebers can't called by the class name
            c1.Add();
            Calculator.Sub();
        }
    }
}
