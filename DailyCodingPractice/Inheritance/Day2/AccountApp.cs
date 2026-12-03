using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Inheritance.Day2
{
    internal class AccountApp
    {
        static void Main(string[] args)
        {
            BankAccount ba1 = new BankAccount();
            ba1.PersonalDetails();
            ba1.AcceptBankData();
            Console.WriteLine("============Full Account Information==========");
            ba1.DisplayPersonData();
            ba1.DisplayBankData();
        }
    }
    class Person3
    {
        public string name;
        public int age; 
        public string phone;
        public void PersonalDetails()
        {
            Console.WriteLine("Enter Name: ");
            name = Console.ReadLine();
            Console.WriteLine("Enter Age: ");
            age = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Mobile No.: ");
            phone = Console.ReadLine();
        }
        public void DisplayPersonData()
        {
            Console.WriteLine($"Name: {name}\nAge: {age}\nMobile number: {phone}");
        }
    }
    class BankAccount:Person3
    {
        public int accNo;
        public double bal;
        public void AcceptBankData()
        {
            Console.WriteLine("Enter Account Number: ");
            accNo = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Balance: ");
            bal = double.Parse(Console.ReadLine());
        }
        public void DisplayBankData()
        {
            Console.WriteLine($"Account Number: {accNo}\nBalance: {bal}");
        }
    }
}
