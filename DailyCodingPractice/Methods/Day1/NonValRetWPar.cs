using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace DailyCodingPractice.Methods.Day1
{
    internal class NonValRetWPar
    {
        void Test2(int x, int ub)
        {
            for (int i = 1; i <= ub; i++)
            {
                Console.WriteLine($"{x} * {i} = {x*i}");
            }
        }
        static void Main(string[] args)
        {
            NonValRetWPar nvrwp = new NonValRetWPar();
            nvrwp.Test2(8, 15);
        }
    }
}
