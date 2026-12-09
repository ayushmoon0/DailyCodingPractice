using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Abstraction
{
    internal class PaymentApp
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your choice (Card/Cash): ");
            string choice = Console.ReadLine();
            if (choice=="Card")
            {
            Console.WriteLine("Enter the amount: ");
            double amt = double.Parse(Console.ReadLine());
                CardPayment card = new CardPayment();
                card.MakePayment(amt);
            }
            else if (choice=="Cash")
            {
            Console.WriteLine("Enter the amount: ");
            double amt = double.Parse(Console.ReadLine());
                CashPayment cash = new CashPayment();
                cash.MakePayment(amt);
            }
            else
            {
                Console.WriteLine("Invalid Choice!!");
            }
        }
    }
    abstract class Payment
    {
        abstract public void MakePayment(double amount);
    }
    class CashPayment:Payment
    {
        public override void MakePayment(double amount)
        {
            Console.WriteLine($"Payment of Rs. {amount} completed using Cash.");
        }
    }
    class CardPayment:Payment
    {
        public override void MakePayment(double amount)
        {
            Console.WriteLine($"Payment of Rs. {amount} completed using Card.");
        }
    }
}
