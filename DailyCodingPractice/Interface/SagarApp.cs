//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace DailyCodingPractice.Interface
//{
//    internal class SagarApp
//    {
//        static void Main()
//        {
//            Console.WriteLine("Enter Two numbers: ");
//            int n = int.Parse(Console.ReadLine());
//            int n1 = int.Parse(Console.ReadLine());
//            Calculator c = new Calculator();
//            Console.WriteLine($"Sum = {c.Add(n, n1)}");
//            Console.WriteLine($"Difference = {c.Subtract(n, n1)}");
//            Console.WriteLine($"Product = {c.Multiply(n, n1)}");
//        }
//    }

//    sealed class Calculator
//    {
//        public int Add(int a, int b)
//        {
//            return a + b;
//        }
//        public int Subtract(int a, int b)
//        {
//            return a - b;
//        }
//        public int Multiply(int a, int b)
//        {
//            return a * b;
//        }

//    }
//    //class Scientific : Calculator   //sealed class can't be inherited
//    //{

//    //}
//}




//using System;
//using System.Security.Cryptography.X509Certificates;
//interface ICalculator
//{
//    public int Add();
//    public int Subtract();

//}
//class BasicCalculator : ICalculator
//{
//    int a;
//    int b;
//    public BasicCalculator(int a , int b)
//    {
//        this.a = a;
//        this.b = b;
        
//    }
//    public int Add()
//    {
//        return a + b;
//    }
//    public int Subtract()
//    {
//        return a - b;
//    }
//    static void Main()
//    {
//        Console.WriteLine("Enter first number: ");
//        int n = int.Parse(Console.ReadLine());
//        int n1 = int.Parse(Console.ReadLine());
//        BasicCalculator b = new BasicCalculator(n, n1);
//        Console.WriteLine("sum"+b.Add());
//        Console.WriteLine("sub" + b.Subtract());

//    }
//}
