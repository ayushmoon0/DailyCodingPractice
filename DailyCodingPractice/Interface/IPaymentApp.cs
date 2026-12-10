using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Interface
{
    internal class IPaymentApp
    {
        static void Main(string[] args)
        {
            IPayment ip;
            ip = new CreditCardPayment();
            ip.Pay(1500);
            ip = new UpiPayment();
            ip.Pay(500);
            ip = new CashPayment();
            ip.Pay(1000);
        }
    }
    interface IPayment
    {
        void Pay(double amt);
    }
    class CreditCardPayment:IPayment
    {
        public void Pay(double amt)
        {
            Console.WriteLine($"Paid {amt} using Card.");
        }
    }
    class UpiPayment:IPayment
    {
        public void Pay(double amt)
        {
            Console.WriteLine($"Paid {amt} using UPI.");
        }
    }
    class CashPayment:IPayment
    {
        public void Pay(double amt)
        {
            Console.WriteLine($"Paid {amt} using Cash.");
        }
    }
}
