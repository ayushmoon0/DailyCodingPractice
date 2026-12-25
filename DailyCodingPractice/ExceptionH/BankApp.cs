using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.ExceptionH
{
    internal class BankApp
    {
        static void Main(string[] args)
        {
            double balance = 5000;
            Console.WriteLine("Enter withdrawal Amt: ");
            try
            {
                double wAmt = double.Parse(Console.ReadLine());

                if (wAmt > balance)
                {
                    throw new InsufficientBalanceException();
                }
                else
                {
                    balance -= wAmt;
                    Console.WriteLine($"Withdrawn {wAmt}");
                    Console.WriteLine($"Remaining Balance: {balance}");
                }
            }
            catch (InsufficientBalanceException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (FormatException)
            {
                Console.WriteLine("Please enter a valid number.");
            }
            finally
            {
                Console.WriteLine("Thank you for banking with us.");
            }
        }
    }
    class InsufficientBalanceException : ApplicationException
    {
        public override string Message => "Insufficient Balance!";
    }
}
