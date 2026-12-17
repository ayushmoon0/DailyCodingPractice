using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Finalizers
{
    internal class StudentApp
    {
        static void Main(string[] args)
        {
            Student st = new Student();
            Console.ReadLine();
        }
    }
    class Student
    {
        public Student()
        {
            Console.WriteLine("Student created");
        }
        ~Student()
        {
            Console.WriteLine("Student destroyed");
        }
    }
}
