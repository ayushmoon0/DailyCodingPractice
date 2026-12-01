using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace DailyCodingPractice.Entities
{
    internal class Teacher
    {
        int id;
        string name;
        string address;
        long phone;
        string qualification;
        string subject;
        double salary;
        string designation;

        public Teacher(int id, string name, long phone, string qualification, string subject, double salary, string designation, string address)
        {
            this.id = id;
            this.name = name;
            this.phone = phone;
            this.qualification = qualification;
            this.subject = subject;
            this.salary = salary;
            this.designation = designation;
            this.address = address;
        }

        void Display()
        {
            Console.WriteLine("==========TEACHER DETAILS===========");
            Console.WriteLine("Id \t:" + id);
            Console.WriteLine("Name \t:" + name);
            Console.WriteLine("Address :" + address);
            Console.WriteLine("Phohne \t:" + phone);
            Console.WriteLine("Qualification: " + qualification);
            Console.WriteLine("Subject: " + subject);
            Console.WriteLine("Salary\t: " + salary);
            Console.WriteLine("Designation: "+designation);
        }
        static void Main(string[] args)
        {
            Teacher t1 = new Teacher(201,"Sunita Rao",9896500002,"M.Sc B.Ed","Maths",45000,"Senior Teacher","Warangal");
            t1.Display();
        }
    }
}
