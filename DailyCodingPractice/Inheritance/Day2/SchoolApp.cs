using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using static System.Collections.Specialized.BitVector32;

namespace DailyCodingPractice.Inheritance.Day2
{
    internal class SchoolApp
    {
        static void Main(string[] args)
        {
            Student s1 = new Student(1,"Ravi","Hyderabad","9876543210",10,"A",85,2345);
            s1.ShowDetails();
            Teaching t1 = new Teaching(101,"Anita","Warangal","9123456780","Lecturer",50000,"Maths","MSc");
            t1.ShowDetails();
            NonTeaching nt1 = new NonTeaching(201,"Kiran","9988776655","Hyderabad","Clerk",30000,"Accounts",101);
            nt1.ShowDetails();
        }
    }
    class Person
    {
        public int id;
        public string name;
        public string address;
        public string phone;
      public Person(int id, string name, string address, string phone)
        {
            this.id = id;
            this.name = name;
            this.address = address;
            this.phone = phone;
        }
    }
    class Student:Person
    {
        public int class1;
        public string section;
        public double marks;
        public double fees;

        public Student(int id, string name, string address, string phone,int class1, string section, double marks, double fees) :base(id, name, address, phone)
        {
            this.class1 = class1;
            this.section = section;
            this.marks = marks;
            this.fees = fees;
        }
        public void ShowDetails()
        {
            Console.WriteLine("============Student============");
            Console.WriteLine($"Id: {id}\nName: {name}\nPhone: {phone}\nAddress: {address}\nClass: {class1}\nSection: {section}\nMarks: {marks}\nFees: {fees}");
        }
    }
    class Staff:Person
    {
        public string designation;
        public double salary;

        public Staff(int id, string name, string address, string phone,string designation, double salary) : base(id, name, address, phone)
        {
            this.designation = designation;
            this.salary = salary;
        }
    }
    class Teaching:Staff
    {
        public string subject;
        public string qualification;


        public Teaching(int id, string name, string address, string phone, string designation, double salary, string subject, string qualification) : base(id, name, address, phone, designation, salary)
        {
            this.subject = subject;
            this.qualification = qualification;
        }
        public void ShowDetails()
        {
            Console.WriteLine("============Teaching Staff============");
            Console.WriteLine($"Id: {id}\nName: {name}\nPhone: {phone}\nAddress: {address}\nSubject: {subject}\nDesignation: {designation}\nSalary: {salary}\nQualification: {qualification}");
        }
    }
    class NonTeaching:Staff
    {
        public string dName;
        public int mgrId;


        public NonTeaching(int id, string name, string address, string phone, string designation, double salary, string dName, int mgrId) : base(id, name, address, phone, designation, salary)
        {
            this.dName = dName;
            this.mgrId = mgrId;
        }
        public void ShowDetails()
        {
            Console.WriteLine("============Non-Teaching Staff============");
            Console.WriteLine($"Id: {id}\nName: {name}\nPhone: {phone}\nAddress: {address}\nDesignation: {designation}\nSalary: {salary}\nDname: {dName}\nMgrId: {mgrId}");
        }
    }
}
