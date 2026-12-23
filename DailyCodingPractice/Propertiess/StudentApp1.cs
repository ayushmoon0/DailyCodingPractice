using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Propertiess
{
    internal class StudentApp1
    {
        static void Main(string[] args)
        {
            Student1 s1 = new Student1();
            Console.WriteLine("Before\nStudent Name: " + s1.Name);
            s1.Name = "Ayush";
            Console.WriteLine("After\nStudent Name: " + s1.Name);
        }
    }
    class Student1
    {
        string _name = "John";
        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                _name = value;
            }
        }
    }
}
