using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Interface
{
    internal class PrintableApp
    {
        static void Main(string[] args)
        {
            IPrintable1 ip = new Report();
            ip.Print();
        }
    }
    interface IPrintable1
    {
        void Print();
    }
    class Report:IPrintable1
    {
        public void Print()
        {
            Console.WriteLine("Report is printing.");
        }
    }
}
