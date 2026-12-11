using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DailyCodingPractice.Interface
{
    internal class AccountApp
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Initial Savings Account Balance: ");
            double balance = double.Parse(Console.ReadLine());
            SavingsAccount sac = new SavingsAccount(balance);
            Console.WriteLine("Initial balance: " + sac.balance);
            Console.WriteLine("Choose the operation (Deposite/Withdraw): ");
            int choice = int.Parse(Console.ReadLine());
            if (choice == 1)
            {
                Console.WriteLine("Enter amount to Deposit: ");
                double amt = double.Parse(Console.ReadLine());
                sac.Deposit(amt);
            }
            else if (choice == 2)
            {
                Console.WriteLine("Enter amount to Withdraw: ");
                double amt = double.Parse(Console.ReadLine());
                if (sac.balance - amt >= 1000)
                {
                    sac.Withdraw(amt);
                }
                else
                {
                    Console.WriteLine("Insuffiecient Amount!");
                }
            }
            else
            {
                Console.WriteLine("Invalid Choice!");
            }
            Console.WriteLine("Enter Initial Current Account Balance: ");
            balance = double.Parse(Console.ReadLine());
            CurrentAccount cac = new CurrentAccount(balance);
            Console.WriteLine("Initial balance: " + cac.balance);
            Console.WriteLine("Choose the operation (Deposite/Withdraw): ");
            choice = int.Parse(Console.ReadLine());
            if (choice == 2)
            {
                Console.WriteLine("Enter amount to Withdraw: ");
                double amt = double.Parse(Console.ReadLine());
                if (amt <= cac.balance)
                {
                    cac.Withdraw(amt);
                }
                else
                {
                    Console.WriteLine("Insufficient Amount!");
                }
            }
            else if (choice == 1)
            {
                Console.WriteLine("Enter amount to Deposite");
                double amt = double.Parse(Console.ReadLine());
                cac.Deposit(amt);
            }
            else
            {
                Console.WriteLine("Invalid Choice!");
            }
        }
    }
    abstract class Account
    {
        public double balance;
        public void Deposit(double amt)
        {
            balance += amt;
            Console.WriteLine("Balance after deposite: " + balance);
        }
        abstract public void Withdraw(double amt);
    }
    class SavingsAccount : Account
    {
        public SavingsAccount(double balance)
        {
            this.balance = balance;
            Console.WriteLine("Savings Account =>");
        }
        public override void Withdraw(double amt)
        {
            Console.WriteLine($"Withdrawn {amt} successfully!");
            Console.WriteLine($"Balance: {balance - amt}");
        }
    }
    class CurrentAccount : Account
    {
        public CurrentAccount(double balance)
        {
            this.balance = balance;
            Console.WriteLine("Current Account =>");
        }
        public override void Withdraw(double amt)
        {
            Console.WriteLine($"Withdrawn {amt} successfully!");
            Console.WriteLine($"Final Balance: {balance - amt}");
        }
    }
}
