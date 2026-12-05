using DailyCodingPractice;
using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice
{
    class Vehicle
    {
        public string make;
        public string model;
        public int year;
        public double price;
        public Vehicle(string make, string model, int year, double price)
        {
            this.make = make;
            this.model = model;
            this.year = year;
            this.price = price;
        }
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"make: {make} \n model: {model} \n year: {year} \n price: {price}  ");
        }
    }
    class Car : Vehicle
    {
        public int NumberofDoors;
        public Car(string make, string model, int year, double price, int NumberofDoors) : base(make, model, year, price)
        {
            this.NumberofDoors = NumberofDoors;
        }
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"NumberofDoors: {NumberofDoors}");
        }

    }
    class Motorcycle : Vehicle
    {
        public string Type;


        public Motorcycle(string make, string model, int year, double price, string Type) : base(make, model, year, price)
        {
            this.Type = Type;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Type: {Type}");
        }
    }

    class Truck : Vehicle
    {
        public double payloadCapacity;



        public Truck(string make, string model, int year, double price, double payloadCapacity) : base(make, model, year, price)
        {
            this.payloadCapacity = payloadCapacity;
        }
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("PayLoad Capacity: " + payloadCapacity);
        }
    }
    class FileName
    {
        static void Main(string[] args)
        {
            Car c = new Car("Toyota", "Corolla", 2023, 2000000, 4);
            c.DisplayInfo();
            Motorcycle m = new Motorcycle("Honda", "Shine", 2022, 900000, "Sports");
            m.DisplayInfo();
            Truck t = new Truck("Tata", "Prima", 2021, 350000, 18);
            t.DisplayInfo();
        }
    }
}

