using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Encapsulation.Day4_static
{
    internal class Student
    {
        static string CollegeName = "ABC College";
        int StudentId;
        string StudentName;

        public Student(int studentId, string studentName)
        {
            StudentId = studentId;
            StudentName = studentName;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("College Name: "+CollegeName);
            Student s1 = new Student(1,"Anil");
            Student s2 = new Student(2, "Priya");
            Console.WriteLine("Student Id: "+s1.StudentId);
            Console.WriteLine("Student Id: "+s1.StudentName);
            Console.WriteLine("Student Id: "+CollegeName);
            Console.WriteLine("\nStudent Id: "+s2.StudentId);
            Console.WriteLine("Student Id: "+s2.StudentName);
            Console.WriteLine("Student Id: "+CollegeName);
            Student s3 = new(3,"Avinash");
            Console.WriteLine("\nStudent Id: "+s3.StudentId);
            Console.WriteLine("Student Id: "+s3.StudentName);
            Console.WriteLine("Student Id: "+CollegeName);
        }
    }
}
