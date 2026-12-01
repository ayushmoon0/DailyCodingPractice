using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Methods.Day2
{
    internal class CombinedDemo
    {
        void AddAll(params int[] arr)
        {
            int sum = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                sum += arr[i];
            }
            Console.WriteLine("Sum is: " + sum);
        }
        void Greet(string name, string msg="Welcome")
        {

            Console.WriteLine($"{msg} {name}");
        }
        static void Main(string[] args)
        {
            CombinedDemo obj = new CombinedDemo();
            obj.AddAll(5, 10, 15);
            obj.AddAll(1, 2, 3, 4, 5);
            obj.Greet("Ravi");
            obj.Greet("Sita", "Good Morning");
        }
    }
}
