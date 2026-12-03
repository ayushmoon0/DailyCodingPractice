using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace DailyCodingPractice.Inheritance.Day2
{
    internal class ParameterisedConst
    {
        static void Main(string[] args)
        {
            Student2 s1 = new Student2(1,"Ravi","9638852741", "Hyderabad",12,"A",89.8,30000);
        }
    }
    class Person2
    {
        public int id;
        public string name;
        public string phone;
        public string address;

        public Person2(int id, string name, string phone, string address)
        {
            Console.WriteLine("Person constructor is called: "+name);
            this.id = id;
            this.name = name;
            this.phone = phone;
            this.address = address;
        }
    }
    class Student2: Person2
    {
        public int class1;
        public string section;
        public double marks;
        public double fees;

        public Student2(int id, string name, string phone, string address,int class1, string section, double marks, double fees):base(id, name, phone, address)
        {
            this.class1 = class1;
            this.section = section;
            this.marks = marks;
            this.fees = fees;
            Console.WriteLine($"Student constructor is called: Class {class1}, Section: {section}");
        }
    }
}
