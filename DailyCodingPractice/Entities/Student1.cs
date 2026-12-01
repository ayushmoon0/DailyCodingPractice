using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Entities
{
    internal class Student1
    {
        int id;
        string name;
        string address;
        long phone;
        int class1;
        string section;
        int fees;
        int marks;
        string grade;


        public Student1(int id, string name, string address, long phone, int class1, string section, int fees, int marks, string grade)
        {
            this.id = id;
            this.name = name;
            this.address = address;
            this.phone = phone;
            this.class1 = class1;
            this.section = section;
            this.fees = fees;
            this.marks = marks;
            this.grade = grade;
        }
        void Display()
        {
            Console.WriteLine("========Student Details============");
            Console.WriteLine("Id\t:" + id);
            Console.WriteLine("Name\t:" + name);
            Console.WriteLine("Address :" + address);
            Console.WriteLine("Phone\t:" + phone);
            Console.WriteLine("Class   :" + class1);
            Console.WriteLine("Section :" + section);
            Console.WriteLine("Fees\t:" + fees);
            Console.WriteLine("Marks\t:" + marks);
            Console.WriteLine("Grade\t:"+grade);
        }

        static void Main(string[] args)
        {
            Student1 s1 = new Student1(1,"Anil","Hyderabad",9876500001,10,"A",25000,82,"A");
            Student1 s2 = new Student1(2,"Priya","Vijayawada",9876500003,10,"B",25000,58,"B");
            s1.Display();
            s2.Display();

        }
    }
}
