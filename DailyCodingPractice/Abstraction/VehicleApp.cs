using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Abstraction
{
    internal class VehicleApp
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Your Choice (Car/Bike): ");
            string choice = Console.ReadLine();
            if(choice=="Car")
            {
                Car c = new Car();
                c.Start();
            }
            else if(choice=="Bike")
            {
                Bike b = new Bike();
                b.Start();
            }
            else
            {
                Console.WriteLine("Invalid Choice!!");
            }
        }
    }
    abstract class Vehicle
    {
        abstract public void Start();
    }
    class Bike : Vehicle
    {
        public override void Start()
        {
            Console.WriteLine("Bike started using self-start.");
        }
    }
    class Car : Vehicle 
    {
        public override void Start()
        {
            Console.WriteLine("Car started using self-start.");
        }
    }

}
