using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalizerProject.Finalizers
{
    internal class CarApp
    {
        static void Main(string[] args)
        {
            Car c1 = new Car();
            Car c2 = c1;
            c1 = null;
            GC.Collect();
            Console.ReadLine();
            c2 = null;
            GC.Collect();
            Console.ReadLine();
        }
    }
    class Car
    {
        public Car()
        {
            Console.WriteLine("Car Created.");
        }
        ~Car()
        {
            Console.WriteLine("Car Destroyed.");
        }
    }
}
