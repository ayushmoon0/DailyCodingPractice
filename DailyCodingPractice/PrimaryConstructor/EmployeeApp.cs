using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.PrimaryConstructor
{
    internal class EmployeeApp
    {
        static void Main(string[] args)
        {
            Employee e1 = new Employee(101, "Ayush", 30000);
            Employee e2 = new Employee(102, "Harsh", 35000);
            e1.DisplayDetails();
            e2.DisplayDetails();
        }
    }
    class Employee(int eid, string name, double basicSal)
    {
        public double CalculateHRA()
        {
            return basicSal * 0.2;
        }
        public double CalculateDA()
        {
            return basicSal * 0.1;
        }
        public double CalculateTotalSal()
        {
            return basicSal + CalculateHRA() + CalculateDA();
        }
        public void DisplayDetails()
        {
            Console.WriteLine("Employee Detaiils:\n---------------------");
            Console.WriteLine($"Employee ID: {eid}\nName: {name}\nBasic Salary: {basicSal}");
            Console.WriteLine($"HRA: {CalculateHRA()}");
            Console.WriteLine($"DA: {CalculateDA()}");
            Console.WriteLine($"Total Salary: {CalculateTotalSal()}\n");
        }
    }
}
