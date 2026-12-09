using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Abstraction
{
    internal class BankAccountApp
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter opening Balance: ");
            double bal = double.Parse(Console.ReadLine());
            Console.WriteLine("Choose Transaction (Withdraw/Deposit): ");
            string choice = Console.ReadLine();
            Console.WriteLine("Enter Amount: ");
            double amt = double.Parse(Console.ReadLine());
            if(choice=="Withdraw" || choice=="withdraw")
            {
                BankAccount ba = new BankAccount(bal);
                ba.WithDraw(amt);
            }
            else if (choice == "Deposit" || choice == "deposit")
            {
                BankAccount ba = new BankAccount(bal);
                ba.Deposit(amt);
            }
            else
            {
                Console.WriteLine("Invalid Choice!!");
            }
        }
    }
    class BankAccount
    {
        double bal;

        public BankAccount(double bal)
        {
            this.bal = bal;
        }

        public void Deposit(double amt)
        {
            Console.WriteLine("Deposit Successful.");
            Console.WriteLine($"Available Balance: {bal+amt}");
        }
        public void WithDraw(double amt)
        {
            Console.WriteLine("Withdrawal Successful.");
            Console.WriteLine($"Available Balance: {bal - amt}");
        }
    }
}
