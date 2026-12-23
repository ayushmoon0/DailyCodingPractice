using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Disposable
{
    internal class ResourceApp
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter resource name: ");
            string name = Console.ReadLine();
            Resource res = new Resource(name);
            Console.WriteLine("Working with " + name);
            res.Dispose();
        }
    }
    class Resource:IDisposable
    {
        string name;
        public Resource(string name)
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
