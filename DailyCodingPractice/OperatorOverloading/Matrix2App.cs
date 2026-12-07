using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.OperatorOverloading
{
    internal class Matrix2
    {
        int a, b, c, d;

        public Matrix2(int a, int b, int c, int d)
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
        }
        public static Matrix2 operator +(Matrix2 m1, Matrix2 m2)
        {
            Matrix2 m = new Matrix2(m1.a + m2.a, m1.b + m2.b , m1.c + m2.c, m1.d + m2.d);
            return m;
        }
        public override string ToString()
        {
            return $"{a}  {b}\n{c}  {d}";
        }
    }
    class Matrix2App
    {
        static void Main(string[] args)
        {
            Matrix2 m1 = new Matrix2(10, 9, 8, 7);
            Matrix2 m2 = new Matrix2(5,4,3,2);
            Matrix2 m3 = new Matrix2(1, 1, 1, 1);
            Matrix2 result = m1 + m2 + m3;
            Console.WriteLine("Result Matrix=>\n--------------");
            Console.WriteLine(result);
        }
    }
}
