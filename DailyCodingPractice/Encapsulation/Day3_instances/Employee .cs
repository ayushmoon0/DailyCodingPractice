using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Methods.Day3_Instances
{
    internal class Employee
    {
        int sal = 25000;
        static void Main(string[] args)
        {
            Employee e1 = new Employee();
            Employee e2 = e1;
            Console.WriteLine(e1.sal + "\t" + e2.sal);
            e2.sal += 5000;
            Console.WriteLine(e1.sal + "\t" + e2.sal);
            e2.sal -= 10000;
            Console.WriteLine(e1.sal + "\t" + e2.sal);
        }
    }
}
