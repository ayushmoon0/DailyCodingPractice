using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.PrimaryConstructor
{
    internal class AccountApp
    {
        static void Main(string[] args)
        {
            Account acc = new Account("Asha", 5000);
            try
            {
                Console.WriteLine("Enter withdraw amount:");
                double wAmt = double.Parse(Console.ReadLine());
                acc.Withdraw(wAmt);
            }
            catch(ApplicationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.WriteLine("Balance: "+acc.Balance);
        }
    }
    class Account(string owner, double balance)
    {
        public string Owner
        {
            get;
        } = owner;

        public double Balance
        {
            get; private set;
        } = balance;

        public void Withdraw(double amount)
        {
            if(amount>Balance)
            {
                throw new ApplicationException("Insufficient Balance!!");
            }
            else
            {
                Balance -= amount;
            }
        }
    }
}
