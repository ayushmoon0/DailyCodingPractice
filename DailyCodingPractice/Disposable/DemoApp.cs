using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Disposable
{
    internal class DemoApp
    {
        static void Main(string[] args)
        {
            Demo demo = new Demo();
            Console.WriteLine("Object created.");
            demo.Dispose();
            Console.WriteLine("Hello");
        }
    }
    class Demo : IDisposable
    {
        public void Dispose()
        {
            Console.WriteLine("Dispose Called.");
        }
    }
}
