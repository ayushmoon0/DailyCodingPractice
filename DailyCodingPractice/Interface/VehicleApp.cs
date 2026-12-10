using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Interface
{
    internal class VehicleApp
    {

        static void Main(string[] args)
        {
            Car c = new Car("Swift");
            ElectricBike eb = new ElectricBike("Ather");
            c.Start();
            c.FuelType();
            eb.Start();
            eb.FuelType();

        }
    }
    abstract class Vehicle
    {
        public string vehicleName;
        public Vehicle(string vehicleName)
        {
            this.vehicleName = vehicleName;
        }
        public void Start()
        {
            Console.WriteLine($"{vehicleName} is starting");
        }
        public abstract void FuelType();
    }
    class Car:Vehicle
    {

        public Car(string vehicleName):base(vehicleName)
        {

        }
        public override void FuelType()
        {
            Console.WriteLine($"{vehicleName} uses Electricity");
        }
    }
    class ElectricBike:Vehicle
    {
        public ElectricBike(string vehicleName) : base(vehicleName)
        {

        }
        public override void FuelType()
        {
            Console.WriteLine($"{vehicleName} uses Petrol");
        }
    }
}
