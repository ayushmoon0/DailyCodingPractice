using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Encapsulation.Day6_static_Non_static
{
    internal class BankAccount
    {
        int id;
        int Balance;
        static int ir=5;
        public BankAccount(int id)
        {
            this.id = id;
        }
        void Deposit(int amt)
        {
            Balance += amt;
        }
        void DisplayBalance()
        {
            Console.WriteLine("Account "+id+" Balance:" + (Balance+((Balance*ir/100))));
         }
        static void ChangeInterestRate(int nir)
        {
            ir = nir;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Interest Rate "+ir+" %");
            BankAccount a1=new BankAccount(1);
            a1.Deposit(1000);
            BankAccount a2=new BankAccount(2);
            a2.Deposit(2000);
            a1.DisplayBalance();
            a2.DisplayBalance();
            ChangeInterestRate(10);
            Console.WriteLine("Interest Rate "+ir+" %");
            a1.DisplayBalance();
            a2.DisplayBalance();
        }
    }
}
