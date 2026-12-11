using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Interface
{
    internal class VehicleApp1
    {
        static void Main(string[] args)
        {
            IVehicle veh = new Car1();
            veh.Start();
            veh.Stop();
        }
    }
    interface IVehicle
    {
        void Start();
        void Stop();
    }
    class Car1:IVehicle
    {
        public void Start()
        {
            Console.WriteLine("Car Started.");
        }
        public void Stop()
        {
            Console.WriteLine("Car Stopped.");
        }
    }
}
