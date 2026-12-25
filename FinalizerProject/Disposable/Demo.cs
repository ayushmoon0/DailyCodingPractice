using System;

class Demo : IDisposable
{
    public void Dispose()
    {
        // TODO 1: print "Dispose called"
    }
}

class Program
{
    static void Main()
    {
        Demo d = new Demo();
        Console.WriteLine("Object created");
        // TODO 2: call Dispose() on d
    }
}