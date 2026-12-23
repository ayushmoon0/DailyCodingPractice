using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Propertiess
{
    internal class ResultApp
    {
        static void Main(string[] args)
        {
            Result r1 = new Result();
            r1.Marks = 85;
            Console.WriteLine("Marks: " + r1.Marks);
            r1.Marks = 150;
            Console.WriteLine("Marks: " + r1.Marks);
        }
    }
    class Result
    {
        int _marks;
        public int Marks
        {
            get
            {
                return _marks;
            }
            set
            {
                if (value >= 0 && value <= 100)
                {
                    _marks = value;
                }
                else
                {
                    Console.WriteLine("Invalid Marks!");
                }
            }
        }
    }
}
