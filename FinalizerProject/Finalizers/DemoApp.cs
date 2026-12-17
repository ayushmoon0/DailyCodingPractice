using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalizerProject.Finalizers
{
    internal class DemoApp
    {
        static void Main(string[] args)
        {
            Demo demo = new Demo();
            Console.ReadLine();
        }
    }
    class Demo
    {
         ~Demo()
        {
            Console.WriteLine("Demo Destroyed.");
        }

        //public is not allowed
        //Only class members can contain destructor
        //Destructor can't have parameter
    }
}
