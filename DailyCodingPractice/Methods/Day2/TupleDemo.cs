using System;
    internal class TupleDemo
    {
        (int, int) GetMinMax(int a, int b, int c)
        {
            int min, max = a;
            if(a<b && a<c)
            {
                min = a;
                if(b>c)
                {
                    max = b;
                }
            }
            else if(b<a && b<c)
            {
                min = b;
                if(c>a)
                {
                    max = c;
                }
            }
            else
            {
                min = c;
            }
            return (min, max);
        }
        static void Main(string[] args)
        {
            TupleDemo obj = new TupleDemo();
        (int min, int max) = obj.GetMinMax(45, 12, 78);
        Console.WriteLine("Smallest Number: " + min);
        Console.WriteLine("Largest Number: " + max);
    }
}
