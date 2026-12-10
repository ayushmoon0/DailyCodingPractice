using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Xml.Linq;

namespace DailyCodingPractice.Interface
{
    class IPrintableApp
    {
        static void Main(string[] args)
        {
            IPrintable ip;
            ip=new Student("Kiran",85);
            ip.Print();
            ip = new Invoice(5001, 2500);
            ip.Print();
        }
    }
    internal interface IPrintable
    {
        void Print();
    }
    class Student:IPrintable
    {
        string name;
        int marks;
        public Student(string name, int marks)
        {
            this.name = name;
            this.marks = marks;
        }
        public void Print()
        {
            Console.WriteLine($"Student: {name}, Marks: {marks}");
        }
    }
    class Invoice:IPrintable
    {
        int invoiceNo;
        double amt;
        public Invoice(int invoiceNo, double amt)
        {
            this.invoiceNo = invoiceNo;
            this.amt = amt;
        }
       public void Print()
        {
            Console.WriteLine($"Invoice No: {invoiceNo}, Amout: {amt}");
        }
    }
}
