using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Inheritance.Day1
{
    class Car : Vehicle
    {
        public Car()
        {
            Console.WriteLine("Car constructor is called.");
        }
        public void Drive()
        {
            Console.WriteLine("Car is driving.");
        }
        public void Park()
        {
            Console.WriteLine("Car is parked.");
        }
        static void Main(string[] args)
        {
            Car car = new Car();
            car.Start();
            car.Stop();
            car.Drive();
            car.Park();
        }
    }
        class Vehicle
        {
        public Vehicle()
        {
            Console.WriteLine("Vehicle constructor is called.");
        }
        public void Start()
        {
            Console.WriteLine("Vehicle started");
        }
        public void Stop()
        {
            Console.WriteLine("Vehicle stopped");
        }
    }
}
