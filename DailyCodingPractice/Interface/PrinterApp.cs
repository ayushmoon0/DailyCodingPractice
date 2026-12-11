using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Interface
{
    internal class PrinterApp
    {
        static void Main(string[] args)
        {
            Printer ptr = new LaserPrinter();
            ptr.Print();
        }
    }
    class Printer
    {
        public virtual void Print()
        {

        }
    }
    class LaserPrinter:Printer
    {
        public sealed override void Print()
        {
            Console.WriteLine("Laser printer is printing.");
        }
    }
    class ColorLaserPrinter:LaserPrinter
    {
        //public sealed override void Print()    //It can't override sealed print()
        //{

        //}
    }
}
