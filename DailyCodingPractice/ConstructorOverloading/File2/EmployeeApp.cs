using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.ConstructorOverloading.File2
{
    internal class EmployeeApp
    {
        static void Main(string[] args)
        {
            Employee e1 = new Employee(1,"Kiran",30000);
            Employee e2 = new Employee(e1);
            Console.WriteLine("Original Object (e1)\n----------------------");
            e1.Display();
            Console.WriteLine("Copied Object (e2) after increasing salary\n----------------------");
            e2.IncreaseSalary(5000);
            e2.Display();
        }
    }
    class Employee
    {
        int empId;
        string empName;
        double salary;

        public Employee(int empId, string empName, double salary)
        {
            this.empId = empId;
            this.empName = empName;
            this.salary = salary;
        }
        public Employee(Employee e)
        {
            this.empId = e.empId;
            this.empName = e.empName;
            this.salary = e.salary;
        }

        public Employee()
        {
        }

        public void IncreaseSalary(double amt)
        {
            salary += amt;
        }
        public void Display()
        {
            Console.WriteLine($"Employee ID: {empId}\nEmployee Name: {empName}\nSalary: {salary}\n");
        }
    }
}
