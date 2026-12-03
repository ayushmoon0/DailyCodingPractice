using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Inheritance.Day2
{
   // internal class C:A,B
        class C: A
    {
        static void Main(string[] args)
        {
            C obj = new C();
            //obj.Show();         //Class 'C' cannot have multiple base classes: 'A' and 'B'
        }
    }
    class A
    {
        public void Show()
        {
            Console.WriteLine("A");
        }
    }
    class B
    {
        public void Show()
        {
            Console.WriteLine("B");
        }
    }
}
