using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Inheritance.Day1
{
    internal class Student:Person
    {
        public void ShowCourse()
        {
            Console.WriteLine("Student course is C#.NET.");
        }
        static void Main(string[] args)
        {
            Student s = new Student();
            Person p = s;
            Student obj1 = (Student)p;
            Student obj2 = p as Student;
            obj1.ShowName();
            obj1.ShowCourse(); 
            obj2.ShowName();
            obj2.ShowCourse(); 
        }
    }

    class Person
    {
        public void ShowName()
        {
            Console.WriteLine("Person name is Ravi");
        }
    }

}
