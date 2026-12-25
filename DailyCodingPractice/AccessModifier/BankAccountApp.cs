using System;
using System.Collections.Generic;
using System.Text;

namespace Q1_PublicMember.AccessModifier
{
    internal class BankAccountApp
    {
        static void Main(string[] args)
        {
            BankAccount ba = new BankAccount();
            ba.Deposit(5000);
            ba.ShowBalance();
            //BankAccount.balance;        //Inaccessible due its protection level
        }
    }
    class BankAccount
    {
        int balance;
        public void Deposit(int amt)
        {
            balance += amt;
            Console.WriteLine($"${amt} Deposit Success!!");
        }
        public void ShowBalance()
        {
            Console.WriteLine("Acc Balance: "+balance);
        }
    }
}
