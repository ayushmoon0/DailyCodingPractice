using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Interface
{
    internal class AccountApp
    {
        static void Main(string[] args)
        {
            Account ac;
            ac = new SavingsAccount();
            Console.WriteLine("Initial balance: "+ac.balance);
            ac.Deposit(500);
            ac.Withdraw(2000);
            ac = new CurrentAccount();
            Console.WriteLine("Initial balance: " + ac.balance);
            ac.Withdraw(2000);
            ac.Deposit(5000);
        }
    }
    abstract class Account
    {
        public double balance;
        public void Deposit(double amt)
        {
            balance += amt;
            Console.WriteLine("Balance after deposite: " +balance);
        }
        abstract public void Withdraw(double amt);
    }
    class SavingsAccount:Account
    {
        double balance = 2000;
        public SavingsAccount()
        {
            Console.WriteLine("Savings Account =>");
        }
        public override void Withdraw(double amt)
        {
            if ((balance-amt)<1000)
            {
            Console.WriteLine("Insufficient balance!");
            }
            else
            {
                Console.WriteLine($"Withdrawn {amt} successfully!");
                Console.WriteLine($"Balance: {balance-amt}");
            }
        }
    }
    class CurrentAccount:Account
    {
        public CurrentAccount()
        {
            Console.WriteLine("Current Account =>");
        }
        public override void Withdraw(double amt)
        {
            if (balance>=amt)
            {
                Console.WriteLine($"Withdrawn {amt} successfully!");
                Console.WriteLine($"Final Balance: {balance-amt}");
            }
            else
            {
            Console.WriteLine("Insufficient Balance!");
            }
        }
    }
}
