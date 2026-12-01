using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Methods.Day2
{
    internal class MethodParameters
    {
        void AddParams(params double[]  arr)
        {
            double sum = 0;
            int count = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                sum += arr[i];
                count++;
            }
            Console.WriteLine($"Sum of {count} no's in the array is: {sum}");
        }
        static void Main(string[] args)
        {
            MethodParameters obj = new MethodParameters();
            obj.AddParams(56.87);
            obj.AddParams(78, 12.35);
            obj.AddParams(12.34, 56.32, 87.21);
            obj.AddParams(10, 20, 30, 40, 50);
        }
    }
}
