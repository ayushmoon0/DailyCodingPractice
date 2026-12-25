using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.PrimaryConstructor
{
    internal class StudentApp
    {
        static void Main(string[] args)
        {
            Student s1 = new Student("Ayush", 21, "DotNet", 101);
            Student s2 = new Student("Prem", 22, "DotNet", 102);
            s1.DisplayDetails();
            s2.DisplayDetails();
        }
    }
    class Student(string name, int age, string course, int rollNo)
    {
        public void DisplayDetails()
        {
            Console.WriteLine($"Student Details:\n----------------\nName: {name}\nAge: {age}\nCourse: {course}\nRoll Number: {rollNo}\n");
        }
    }
}
