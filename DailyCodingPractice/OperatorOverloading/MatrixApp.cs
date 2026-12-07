using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace DailyCodingPractice.OperatorOverloading
{
    internal class Matrix
    {
        public int a, b, c, d;

        public Matrix(int a, int b, int c, int d)
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
        }
        
        public static Matrix operator +(Matrix m1, Matrix m2)
        {
            Matrix m = new Matrix(m1.a + m2.a, m1.b + m2.b, m1.c + m2.c, m1.d + m2.d);
            return m;
        }
        public static Matrix operator -(Matrix m1,Matrix m2)
        {
            Matrix m = new Matrix(m1.a - m2.a, m1.b-m2.b, m1.c - m2.c, m1.d - m2.d);
            return m;
        }
        public override string ToString()
        {
            return $"{a}  {b}\n{c}  {d}\n";
        }
    }
    class MatrixApp
    {
        static void Main(string[] args)
        {
            Console.WriteLine("'+' operator overloading =>");
            Console.WriteLine("-------------------------------");
            Matrix m1 = new Matrix(1,2,3,4);
            Matrix m2 = new Matrix(5,6,7,8);
            Console.WriteLine("Matrix-1 =>\n" + "-----------");
            Console.WriteLine(m1);
            Console.WriteLine("Matrix-2 =>\n" + "-----------");
            Console.WriteLine(m2);
            Matrix m3 = m1 + m2;
            Console.WriteLine("Result Matrix =>\n" + "----------------");
            Console.WriteLine(m3);
            Console.WriteLine("\n'-' operator overloading =>");
            Console.WriteLine("-------------------------------");
            Matrix m4 = new Matrix(20,19,18,17);
            Matrix m5 = new Matrix(15,14,13,12);
            Console.WriteLine("Matrix-4 =>\n" + "-----------");
            Console.WriteLine(m4);
            Console.WriteLine("Matrix-5 =>\n" + "-----------");
            Console.WriteLine(m5);
            m3 = m4 - m5;
            Console.WriteLine("Result Matrix =>\n" + "----------------");
            Console.WriteLine(m3);
        }
    }
}
