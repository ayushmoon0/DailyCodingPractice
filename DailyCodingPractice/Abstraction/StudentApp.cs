using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Abstraction
{
    internal class StudentApp
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Student Name: ");
            string name = Console.ReadLine();
            Console.WriteLine("Enter Roll No: ");
            int rollNo = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Marks: ");
                int marks = int.Parse(Console.ReadLine());
            while(marks < 0 || marks > 100)
            {
                Console.WriteLine("Re-enter the marks!!");
                marks = int.Parse(Console.ReadLine());
            }
            Student st = new Student(name, rollNo, marks);
            Console.WriteLine("Student Details: ");
            Console.WriteLine("Name: "+st.GetName());
            Console.WriteLine("Roll No: "+st.GetRollNo());
            Console.WriteLine("Marks: "+st.GetMarks());
        }
    }
    class Student
    {
        string name;
        int rollNo;
        int marks;

        public Student(string name, int rollNo, int marks)
        {
            this.name = name;
            this.rollNo = rollNo;
            this.marks = marks;
        }
        public string GetName()
        {
            return name;
        }
       public int GetRollNo()
        {
            return rollNo;
        }
        public int GetMarks()
        {
            return marks;
        }
    }
}
