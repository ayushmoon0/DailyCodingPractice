using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Methods.Day2
{
    internal class StudentTuple
    {
        (string, int, double) GetStudent()
        {
            return ("Ravi", 21, 87.5);
        }
        static void Main(string[] args)
        {
            StudentTuple obj = new StudentTuple();
            (string name, int age, double marks) = obj.GetStudent();
            Console.WriteLine("Name: "+ name);
            Console.WriteLine("Age: " + age);
            Console.WriteLine("Marks: "+marks);
        }
    }
}
