using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Methods.Day3
{
    internal class Counter
    {
        int count = 0;
        void Increment()
        {
            count++;
        }
        static void Main(string[] args)
        {
            Counter c1 = new Counter();
            Counter c2 = new Counter();
            Counter c3 = c1;
            c1.Increment();
            c2.Increment();
            c3.Increment();
            Console.WriteLine("C1 => "+c1.count);
            Console.WriteLine("C2 => "+c2.count);
            Console.WriteLine("C3 => "+c3.count);
        }
    }
}
