using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.ConstructorOverloading.File2
{
    internal class StudentApp
    {
        static void Main(string[] args)
        {
            Student s1 = new Student(101,"Ravi",85);
            Student s2 = new Student(s1);
            Console.WriteLine("Original Object (s1) =>\n----------------------");
            s1.Display();
            Console.WriteLine("Copied Object (s2) =>\n----------------------");
            s2.Display();
        }
    }
    class Student
    {
        int studentId;
        string name;
        int marks;

        public Student(int studentId, string name, int marks)
        {
            this.studentId = studentId;
            this.name = name;
            this.marks = marks;
        }
        public Student(Student s)
        {
            this.studentId = s.studentId;
            this.name = s.name;
            this.marks = s.marks;
        }

        public Student()
        {
        }

        public void Display()
        {
            Console.WriteLine($"Student ID: {studentId}\nStudent Name: {name}\nMarks: {marks}\n");
        }
    }
}
