using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Assignment1
{
    internal class Triangle
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter 3 sides: ");
            int side1 = int.Parse(Console.ReadLine());
            int side2 = int.Parse(Console.ReadLine());
            int side3 = int.Parse(Console.ReadLine());
            if ((side1+side2)>side3 || (side1+side3)>side2 || (side2+side3)>side1)
            {
                if (side1 == side2 && side1 == side3)
                {
                    Console.WriteLine("It is a Equilateral Triangle..!");
                }
                else if (side1 == side2 || side2 == side3 || side1 == side3)
                {
                    Console.WriteLine("It is a Isosceles Triangle..!");
                }
                else
                {
                    Console.WriteLine("It is a Scalene Triangle..!");
                }
            }
            else
            {
                Console.WriteLine("It is not a valid Triangle! :(");
            }
        }
    }
}
