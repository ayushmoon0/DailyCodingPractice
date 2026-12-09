using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.ConstructorOverloading.File1
{
    internal class TimeApp
    {
        static void Main(string[] args)
        {
            Time t1 = new Time();
            t1.Display();
            Time t2 = new Time(10);
            t2.Display();
            Time t3 = new Time(10,30);
            t3.Display();
            Time t4 = new Time(10,30,45);
            t4.Display();
        }
    }
    class Time
    {
        int hour;
        int min;
        int sec;

        public Time()
        {
        }

        public Time(int hour)
        {
            this.hour = hour;
        }

        public Time(int hour, int min) : this(hour)
        {
            this.min = min;
        }

        public Time(int hour, int min, int sec) : this(hour, min)
        {
            this.sec = sec;
        }
        public void Display()
        {
            Console.WriteLine($"{hour.ToString("D2")}:{min.ToString("D2")}:{sec.ToString("D2")}");
        }
    }
}
