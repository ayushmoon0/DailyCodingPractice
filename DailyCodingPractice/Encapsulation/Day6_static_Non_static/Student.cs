using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Encapsulation.Day6_static_Non_static
{
    internal class Student
    {
        string name;
        static string collegeName="ABC College";
        public Student(string name)
        {
            this.name = name;
        }
        internal void Display()
        {
            Console.WriteLine("Student Name: "+name);
            Console.WriteLine("College Name: "+collegeName);
        }
        static internal void DisplayStatic()
        {
            Console.WriteLine("College Name:  "+collegeName);
        }
    }
class Test1
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter student name: ");
        string name = Console.ReadLine();
        Student s1 = new Student(name);
        s1.Display();
        Student.DisplayStatic();
    }
}
}