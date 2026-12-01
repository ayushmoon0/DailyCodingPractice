using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace DailyCodingPractice.Encapsulation.Day5_fields
{
    internal class Student
    {
        int marks;
        readonly int rollNo;
        public Student(int rollNo, int marks)
        {
            this.rollNo = rollNo;
            this.marks = marks;
        }


        static void Main(string[] args)
        {
            Student s1 = new Student(101,65);
            Student s2 = new Student(102, 80);
            Console.WriteLine($"Roll No: {s1.rollNo}, Marks: {s1.marks}");
            Console.WriteLine($"Roll No: {s2.rollNo}, Marks: {s2.marks}");
            Console.WriteLine("After Modification");
            s1.marks = 90;
            s2.marks = 95;
           // s1.rollNo = 103;
           // s2.rollNo = 104;
            Console.WriteLine($"Roll No: {s1.rollNo}, Marks: {s1.marks}");
            Console.WriteLine($"Roll No: {s2.rollNo}, Marks: {s2.marks}");

        }
    }
}
