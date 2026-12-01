using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Methods.Day2
{
    internal class InterestDemo
    {
        void CalculateInterest(double principal,int years=1,int rate=5)
        {
            Console.WriteLine("Simple Interest: "+(principal*years*rate)/100);
        }
        static void Main(string[] args)
        {
            InterestDemo obj = new InterestDemo();
            obj.CalculateInterest(1000);
            obj.CalculateInterest(1000,2);
            obj.CalculateInterest(1000,2,10);
            obj.CalculateInterest(1000,rate:8);
        }
    }
}
