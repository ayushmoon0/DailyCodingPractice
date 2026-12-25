using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Propertiess
{
    internal class AccountApp
    {
        static void Main(string[] args)
        {
            Account acc = new Account();
            Console.WriteLine("Balance: " + acc.Balance);
            acc.Status = true;
            Console.WriteLine("Balance: " + acc.Balance);
            acc.Balance = 300;
            Console.WriteLine("Balance: " + acc.Balance);
            acc.Balance = 8000;
            Console.WriteLine("Balance: " + acc.Balance);
            Console.WriteLine("Hello! My name is Ayush!!");
        }
    }
    class Account
    {
        bool _status;
        double _balance;

        public Account()
        {
            _status = false;
            _balance = 5000;
        }

        public bool Status
        {
            get
            {
                return _status;
            }
            set
            {
                _status = value;
            }
        }
        public double Balance
        {
            get
            {
                if (_status)
                    return _balance;
                return 0;
            }
            set
            {
                if (_status == true && value >= 500)
                    _balance = value;
            }
        }
    }
}
