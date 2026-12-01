using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Methods.Day3_Instances
{
    internal class Student
    {
        int id;
        string name;
        void Display()
        {
            Console.WriteLine(id+"\t"+name);
        }
        static void Main(string[] args)
        {
            Student s1 = new Student();
            s1.name = "Ravi";
            s1.id = 101;
            s1.Display();
            Student s2 = new Student();
            s2.name = "Sita";
            s2.id = 102;
            s2.Display();
            s1.name = "Kiran";
            s1.Display();
            s2.Display();
        }
    }
}
