using System;

namespace DailyCodingPractice.Disposable
{
    internal class ResourceApp2
    {
        static void Main(string[] args)
        {
            using (Resource2 r = new Resource2("First"))
            {
                Console.WriteLine("Using First");
            }

            using (Resource2 r1 = new Resource2("Second"))
            {
                Console.WriteLine("Using Second");
            }
        } // r1.Dispose() runs here first, then r.Dispose()
    }

    class Resource2:IDisposable
    {
        string name;
        public Resource2(string name)
        {
            this.name = name;
            Console.WriteLine($"{name} opened.");
        }
        public void Dispose()
        {
            Console.WriteLine($"{name} closed.");
        }
    }
}