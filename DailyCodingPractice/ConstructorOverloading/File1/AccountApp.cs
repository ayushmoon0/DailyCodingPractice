using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.ConstructorOverloading.File1
{
    internal class AccountApp
    {
        static void Main(string[] args)
        {
            Account a1 = new Account();
            Console.WriteLine("S1 Display ==>\n---------------");
            a1.Display();
            Account a2 = new Account(5001);
            Console.WriteLine("S2 Display ==>\n---------------");
            a2.Display();
            Account a3 = new Account(25000.5);
            Console.WriteLine("S3 Display ==>\n---------------");
            a3.Display();
            Account a4 = new Account(5001,25000.5);
            Console.WriteLine("S4 Display ==>\n---------------");
            a4.Display();
        }
    }
    class Account
    {
        int accNo;
        double balance;

        public Account()
        {
        }
        public Account(int accNo)
        {
            this.accNo = accNo;
        }
        public Account(double balance)
        {
            this.balance = balance;
        }
        public Account(int accNo, double balance)
        {
            this.accNo = accNo;
            this.balance = balance;
        }
        public void Display()
        {
            Console.WriteLine($"Account No: {accNo}, Balance: {balance}\n");
        }
    }
}
