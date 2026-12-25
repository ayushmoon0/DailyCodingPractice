using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.ExceptionH
{
    internal class Problem1
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Enter a number:");
                int x = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter 2nd number:");
                int y = int.Parse(Console.ReadLine());
                int z = x / y;
                Console.WriteLine("Result of Division: " + z);
            } 
            catch(DivideByZeroException)
            {
                Console.WriteLine("Value of divisor can't be zero.");
            }
            catch(FormatException)
            {
                Console.WriteLine("Input values must be integers.");
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.WriteLine("End of Program");
        }
    }
}
