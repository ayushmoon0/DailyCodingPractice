using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Inheritance.Day1
{
    internal class SavingsAccount:Account
    {
        public void AddInterest()
        {
            Console.WriteLine("Interest added.");
        }
        static void Main(string[] args)
        {
            SavingsAccount sa = new SavingsAccount();
            Account acc = sa;
            acc.Deposit();
            acc.Withdraw();
            //acc.AddInterest();      //Can't call child class method using parent class reference.
            sa.AddInterest();
        }
    }
    class Account
    {
        public void Deposit()
        {
            Console.WriteLine("Amount deposited.");
        }
        public void Withdraw()
        {
            Console.WriteLine("Amount withdrawn.");
        }
    }
}
