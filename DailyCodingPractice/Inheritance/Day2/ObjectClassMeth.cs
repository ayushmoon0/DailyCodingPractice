using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Inheritance.Day2
{
    internal class ObjectClassMeth
    {
        static void Main(string[] args)
        {
            Student3 s1 = new Student3();
            Student3 s2 = new Student3();
            Teacher3 t1 = new Teacher3();
            Console.WriteLine(s1.GetType());
            Console.WriteLine(s2.GetType());
            Console.WriteLine(t1.GetType());
            Console.WriteLine(s1.ToString());
            Console.WriteLine(s1.Equals(s2));
            Console.WriteLine(s1.Equals(s1));
        }
    }

    class Student3
    {

    }
    class Teacher3
    {

    }
}
