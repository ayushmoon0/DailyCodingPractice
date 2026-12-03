using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace DailyCodingPractice.Inheritance.Day2
{
    internal class ConstructorCall
    {
        static void Main(string[] args)
        {
            Teaching1 t1 = new Teaching1();
        }
    }
    class Person1
    {
        public Person1()
        {
            Console.WriteLine("Person constructor is called.");
        }
    }
    class Staff1:Person1
    {
        public Staff1()
        {
            Console.WriteLine("Staff constructor is called.");
        }
    }
    class Teaching1:Staff1
    {
        public Teaching1()
        {
            Console.WriteLine("Teaching constructor is called.");
        }
    }
}
