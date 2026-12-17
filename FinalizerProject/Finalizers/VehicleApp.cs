using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalizerProject.Finalizers
{
    internal class VehicleApp
    {
        static void Main(string[] args)
        {
            Bike b1 = new Bike();
            b1 = null;
            GC.Collect();
            Console.ReadLine();
        }
    }
    class Vehicle
    {
        public Vehicle()
        {
            Console.WriteLine("Vehicle created");
        }
        ~Vehicle()
        {
            Console.WriteLine("Vehicle Destroyed.");
        }
    }
    class Bike : Vehicle
    {
        public Bike()
        {
            Console.WriteLine("Bike created.");
        }
        ~Bike()
        {
            Console.WriteLine("Bike Destroyed.");
        }
    }
}
