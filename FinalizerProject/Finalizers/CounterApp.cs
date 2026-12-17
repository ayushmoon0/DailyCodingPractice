using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalizerProject.Finalizers
{
    internal class CounterApp
    {
        static void Main(string[] args)
        {
            Counter c1 = new Counter();
            Counter c2 = new Counter();
            Counter c3 = new Counter();
            Counter c4 = new Counter();
            Counter c5 = new Counter();
            c1 = null;
            c2 = null;
            c3 = null;
            GC.Collect();
            Console.ReadLine();
        }
    }
    class Counter
    {
        static int created;
        static int destroyed;
        public Counter()
        {
            created++;
            Console.WriteLine("Constructor: "+created);
        }
        ~Counter()
        {
            destroyed++;
            Console.WriteLine("Destructor: "+destroyed);
        }
    }
}
