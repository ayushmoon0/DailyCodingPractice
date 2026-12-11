using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Interface.Structure
{
    internal class StudentApp
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Roll Number: ");
            int rollNo = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Name: ");
            string name = Console.ReadLine();
            Console.WriteLine("Enter Marks: ");
            double marks = double.Parse(Console.ReadLine());
            Student s1;
            s1.rollNo = rollNo;
            s1.name = name;
            s1.marks = marks;
            s1.DisplayDetails();
        }
    }
    struct Student
    {
        public int rollNo;
        public string name;
        public double marks;
        public void DisplayDetails()
        {
            Console.WriteLine($"Student Datails: \nRoll Number: {rollNo}\nName: {name}\nMarks: {marks}");
        }
    }
}
