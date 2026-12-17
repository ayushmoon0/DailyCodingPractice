using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace FinalizerProject.Finalizers
{
    internal class MobileApp
    {
        static void Main(string[] args)
        {
            Mobile m1 = new Mobile();
            Mobile m2 = new Mobile();
            m1 = null;
            GC.Collect();
            Console.ReadLine();
        }
    }
    class Mobile
    {
        public Mobile()
        {
            Console.WriteLine("Mobile Created");
        }
        ~Mobile()
        {
            Console.WriteLine("Mobile Destroyed.");
        }
    }
}
