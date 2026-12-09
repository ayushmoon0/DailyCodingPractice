using DailyCodingPractice.Methods.Day2;
using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.ConstructorOverloading.File1
{
    internal class StudentApp
    {
        static void Main(string[] args)
        {
            Student s1 = new Student();
            Console.WriteLine("S1 Display ==>\n---------------");
            s1.Display();
            Student s2 = new Student(101);
            Console.WriteLine("S2 Display ==>\n---------------");
            s2.Display();
            Student s3 = new Student("Ravi");
            Console.WriteLine("S3 Display ==>\n---------------");
            s3.Display();
            Student s4 = new Student(102,"Sita");
            Console.WriteLine("S4 Display ==>\n---------------");
            s4.Display();
        }
    }
    class Student
    {
        int rollNo;
        string name;

        public Student()
        {
        }

        public Student(int rollNo)
        {
            this.rollNo = rollNo;
        }

        public Student(string name)
        {
            this.name = name;
        }

        public Student(int rollNo, string name)
        {
            this.rollNo = rollNo;
            this.name = name;
        }
        public void Display()
        {
            Console.WriteLine($"Roll No : {rollNo}, Name: {name}\n");
        }
    }
}
