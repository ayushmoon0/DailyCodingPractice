using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Interface
{
    internal class BankApp
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the Opening Balance: ");
            double balance = double.Parse(Console.ReadLine());
            IBankAccount iba = new SavingsAccount1(balance);
            Console.WriteLine("Enter Deposit Amouont: ");
            double amt = double.Parse(Console.ReadLine());
            iba.Deposit(amt);
            iba.CheckBalance();
        }
    }
    interface IBankAccount
    {
        void Deposit(double amt);
        void CheckBalance();
    }
    class SavingsAccount1:IBankAccount
    {
        double balance;
        public SavingsAccount1(double balance)
        { 
            this.balance = balance;
            Console.WriteLine("Opening Balance: "+balance);
        }
        public void Deposit(double amt)
        {
            Console.WriteLine($"{amt} Amount Deposited!!");
            balance += amt;
        }
        public void CheckBalance()
        {
            Console.WriteLine("Current Balance: "+balance);
        }
    }
}
