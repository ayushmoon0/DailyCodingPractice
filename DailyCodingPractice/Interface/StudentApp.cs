using DailyCodingPractice.Abstraction;
using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Interface
{
    internal class StudentApp
    {
        static void Main(string[] args)
        {
            IStudent stud = new Student1("Pooja", 101);
            stud.DisplayDetails();
        }
    }
    interface IStudent
    {
        void DisplayDetails();
    }
    class Student1:IStudent
    {
        string name;
        int rollNo;

        public Student1(string name, int rollNo)
        {
            this.name = name;
            this.rollNo = rollNo;
        }

        public void DisplayDetails()
        {
            Console.WriteLine($"Student Name: {name}\nRoll Number: {rollNo}");
        }
    }
}
