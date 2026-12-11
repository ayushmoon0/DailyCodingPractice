using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Interface.InterfaceFile2
{
    internal class PaymentApp
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter payment amount: ");
            int amt = int.Parse(Console.ReadLine());
            Console.WriteLine("Choose Payment Type (1-UPI, 2-Card): ");
            int choice = int.Parse(Console.ReadLine());
            if(choice==1)
            {
                IPayment pay = new UpiPayment();
                pay.Pay(amt);
            }
            else if(choice==2)
            {
                IPayment pay = new CardPayment();
                pay.Pay(amt);
            }
            else
            {
                Console.WriteLine("Invalid Choice!!");
            }
        }
    }
    interface IPayment
    {
        void Pay(int amt);
    }
    class UpiPayment:IPayment
    {
        public void Pay(int amt)
        {
            Console.WriteLine($"{amt} paid successfully using UPI.");
        }
    }
    class CardPayment : IPayment
    {
        public void Pay(int amt)
        {
            Console.WriteLine($"{amt} paid successfully using Card.");
        }
    }
}
