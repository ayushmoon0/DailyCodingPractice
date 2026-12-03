using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Inheritance.Day2
{
    internal class PersonApp
    {
        static void Main(string[] args)
        {
            BankAccount1 ba1 = new BankAccount1("Ayush", 22, "9638527410", "SBI012", 25000);
            Console.WriteLine("===========Full Account Information===========");
            ba1.DisplayPersonData();
            ba1.DisplayBankData();
        }
    }
    class Person4
    {
        public string name;
        public int age;
        public string phoneNo;

        public Person4(string name, int age, string phoneNo)
        {
            this.name = name;
            this.age = age;
            this.phoneNo = phoneNo;
        }

        public void DisplayPersonData()
        {
            Console.WriteLine($"Name: {name}\nAge: {age}\nMobile Number: {phoneNo}");
        }
    }
    class BankAccount1:Person4
    {
        public string accNo;
        public double balance;

        public BankAccount1(string name, int age, string phoneNo,string accNo, double balance):base(name,age,phoneNo)
        {
            this.accNo = accNo;
            this.balance = balance;
        }
        public void DisplayBankData()
        {
            Console.WriteLine("Account Number: " + accNo);
            Console.WriteLine("Balance: "+balance);
        }
    }
}
