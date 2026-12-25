using System;
using System.Collections.Generic;
using System.Text;

namespace Q1_PublicMember.AccessModifier
{
    internal class StudentApp
    {
        static void Main(string[] args)
        {
            string name = "Pooja";
            //Console.WriteLine("Student Name: "+ studentName);    //Student name does not exist for current context
            Student s = new Student(name);
            Console.WriteLine("Student Name: "+s.studentName);
        }
    }
    class Student
    {
        public string studentName;
        public Student(string studentName)
        {
            this.studentName = studentName;
        }
    }
}
