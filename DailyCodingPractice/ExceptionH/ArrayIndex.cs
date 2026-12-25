using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.ExceptionH
{
    internal class ArrayIndex
    {
        static void Main(string[] args)
        {
            int[] marks = { 70, 80, 90 };
            Console.WriteLine("Enter Array Index:");
            int index = int.Parse(Console.ReadLine());
            try
            {
                Console.WriteLine(marks[index]);
            }
            catch(IndexOutOfRangeException)
            {
                //Console.WriteLine("Invalid Index. Enter a number from 0 to 2!!");
                throw new ApplicationException();
            }
        }
    }
}
