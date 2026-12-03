
using System;

namespace DailyCodingPractice.Inheritance.Day1
{
    internal class Manager : Employee
    {
        public void Approve()
        {
            Console.WriteLine("Manager approves the request");
        }

        static void Main(string[] args)
        {
            // Parent class instance
            Employee e = new Employee();

            // Implicit conversion (Compile-time error)
            // Manager m = e;

            // Explicit conversion (Runtime exception)
            try
            {
                Manager m = (Manager)e;
            }
            catch (Exception)
            {
                Console.WriteLine("Parent instance cannot be converted to child class");
            }

            // Child class instance stored in parent reference
            Manager m2 = new Manager();
            Employee e2 = m2;

            // Converting parent reference back to child reference
            Manager m3 = (Manager)e2;

            m3.Work();
            m3.Approve();
        }
    }

    class Employee
    {
        public void Work()
        {
            Console.WriteLine("Employee is working");
        }
    }
}
