using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Abstraction
{
    internal class EmployeeApp1
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Employee ID: ");
            int eid = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Name: ");
            string name = Console.ReadLine();
            Console.WriteLine("Enter Salary: ");
            double sal = double.Parse(Console.ReadLine());
            Employee1 emp = new Employee1(eid, name, sal);
            emp.DisplayDetails();
        }
    }
    class Employee1
    {
        int eid;
        string name;
        double salary;
        public Employee1(int eid, string name, double salary)
        {
            this.eid = eid;
            this.name = name;
            this.salary = salary;
        }
        public void DisplayDetails()
        {
            Console.WriteLine("Employee Details: \n--------------------");
            Console.WriteLine($"Employee ID: {eid}\nName: {name}\nSalary: {salary}");
        }
    }
}
