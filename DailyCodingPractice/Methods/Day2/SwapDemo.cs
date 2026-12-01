using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Methods.Day2
{
    internal class SwapDemo
    {
        void Swap(ref int a, ref int b)
        {
            int temp = a;
            a = b;
            b = temp;
        }
        static void Main(string[] args)
        {
            int a = 10, b=20;
            Console.WriteLine($"Before Swap: a = {a}, b = {b}");
            SwapDemo obj = new SwapDemo();
            obj.Swap(ref a, ref b);
            Console.WriteLine($"After Swap: a = {a}, b = {b}");
        }
    }
}
