using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.OperatorOverloading
{
    internal class Matrix1
    {
        int a, b, c, d;

        public Matrix1(int a, int b, int c, int d)
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
        }
        public static bool operator ==(Matrix1 m1, Matrix1 m2)
        {
            return m1.a == m2.a && m1.b == m2.b && m1.c == m2.c && m1.d == m2.d;
        }
        public static bool operator !=(Matrix1 m1, Matrix1 m2)
        {
            return m1.a != m2.a || m1.b != m2.b || m1.c != m2.c || m1.d != m2.d;
        }
    }
    class Matrix1App
    {
        static void Main(string[] args)
        {
            Matrix1 m1 = new Matrix1(1, 2, 3, 4);
            Matrix1 m2 = new Matrix1(1, 2, 3, 4);
            Matrix1 m3 = new Matrix1(4, 3, 2, 1);
            if (m1 == m2)
            {
                Console.WriteLine("Yes, m1 is equal to m2.");
            }
            if (m1 != m3)
            {
                Console.WriteLine("Yes, m1 is not equal to m3.");
            }

        }
    }
}