using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Encapsulation.Day5_fields
{
    internal class Counter
    {
        static int count;

        public Counter()
        {
            count++;
            Console.WriteLine("Objects created so far: "+count);
        }
        static void Main(string[] args)
        {
            Counter c1 = new Counter();
            Counter c2 = new Counter();
            Counter c3 = new Counter();
        }
    }
}
