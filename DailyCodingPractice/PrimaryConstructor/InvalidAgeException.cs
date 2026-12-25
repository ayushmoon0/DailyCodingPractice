using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.PrimaryConstructor
{
    internal class InvalidAgeException(string message): ApplicationException(message)
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Enter age:");
                int age = int.Parse(Console.ReadLine());
                if (age < 18)
                {
                    throw new InvalidAgeException("Age must be 18 or above.");
                }
                else
                {
                    Console.WriteLine("Eligible.");
                }
            }
            catch (InvalidAgeException ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.WriteLine("End of Program.");
        }
    }
}
