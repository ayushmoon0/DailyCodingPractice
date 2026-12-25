using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.ExceptionH
{
    internal class Problem2
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Enter a number:");
                int x = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter 2nd number:");
                int y = int.Parse(Console.ReadLine());
                if (y == 1)
                    return;
                int z = x / y;
                Console.WriteLine("Result of Division: " + z);
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Value of divisor can't be zero.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Input values must be integers.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Finally block got executed.");
            }
            Console.WriteLine("End of Program");
        }
    }
}
