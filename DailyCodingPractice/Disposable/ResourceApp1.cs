using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Disposable
{
    internal class ResourceApp1
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter resource Name: ");
            string name = Console.ReadLine();
            using Resource1 r = new Resource1(name);
            {
                Console.WriteLine("Working with " + name);
            }
        }
    }
    class Resource1:IDisposable
    {
        string name;
        public Resource1(string name)
        {
            this.name = name;
            Console.WriteLine(name +" Opened.");
        }
        public void Dispose()
        {
            Console.WriteLine(name + " Closed.");
        }
    }
}
