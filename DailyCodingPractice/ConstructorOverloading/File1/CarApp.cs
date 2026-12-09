using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.ConstructorOverloading.File1
{
    internal class CarApp
    {
        static void Main(string[] args)
        {
            Car c1 = new Car();
            Console.WriteLine("C1 Details =>\n----------");
            c1.Display();
            Car c2 = new Car("Swift");
            Console.WriteLine("C1 Details =>\n----------");
            c2.Display();
            Car c3 = new Car("Nexon",2022);
            Console.WriteLine("C1 Details =>\n----------");
            c3.Display();
            Car c4 = new Car("Tesla",2024,true);
            Console.WriteLine("C1 Details =>\n----------");
            c4.Display();
        }
    }
    class Car
    {
        string model;
        int year;
        bool isElectric;

        public Car()
        {
        }

        public Car(string model)
        {
            this.model = model;
        }

        public Car(string model, int year) : this(model)
        {
            this.year = year;
        }

        public Car(string model, int year, bool isElectric) : this(model, year)
        {
            this.isElectric = isElectric;
        }
        public void Display()
        {
            Console.WriteLine($"Model: {model}, Year: {year}, Electric: {isElectric}\n");
        }
    }
}
