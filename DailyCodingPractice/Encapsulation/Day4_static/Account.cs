using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace DailyCodingPractice.Encapsulation.Day4_static
{
    internal class Account
    {
        static int InterestRate;
        int accountNo;
        double balance;

        public Account(int accountNo, double balance)
        {
            this.accountNo = accountNo;
           this.balance = balance;
        }

        static void Main(string[] args)
        {
            InterestRate = 5;
            Account acc1 = new Account(1001,20000);
            Account acc2 = new Account(1002,35000);
            Console.WriteLine("Interest Rate: " + InterestRate);
            Console.WriteLine("Account No : " + acc1.accountNo+ ", Balance: " + acc1.balance);
            Console.WriteLine("Account No : " + acc2.accountNo+ ", Balance: " + acc2.balance);
            InterestRate = 8;
            Console.WriteLine("\nInterest Rate: " + InterestRate);
            Console.WriteLine("Account No : " + acc1.accountNo+ ", Balance: " + acc1.balance);
            Console.WriteLine("Account No : " + acc2.accountNo+ ", Balance: " + acc2.balance);
        }
    }
}
