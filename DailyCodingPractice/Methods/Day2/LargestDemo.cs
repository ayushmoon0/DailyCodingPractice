using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Methods.Day2
{
    internal class LargestDemo
    {
        void FindLargest(params int[] arr)
        {
            int largest = arr[0];
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i]>largest)
                {
                    largest = arr[i];
                }
            }
            Console.WriteLine("Largest Number: "+largest);
        }
        static void Main(string[] args)
        {
            LargestDemo obj = new LargestDemo();
            obj.FindLargest(15, 42, 8);
            obj.FindLargest(100, 250, 75, 310, 90);
        }
    }
}
