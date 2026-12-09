using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.ConstructorOverloading.File1
{
    internal class EmployeeApp
    {
        static void Main(string[] args)
        {
            Employee e1 = new Employee();
            Console.WriteLine("E1 Details =>\n----------");
            e1.Display();
            Employee e2 = new Employee(1);
            Console.WriteLine("E2 Details =>\n----------");
            e2.Display();
            Employee e3 = new Employee(2, "Kiran");
            Console.WriteLine("E3 Details =>\n----------");
            e3.Display();
            Employee e4 = new Employee(3, "Anil", 45000);
            Console.WriteLine("E4 Details =>\n----------");
            e4.Display();
        }
    }
    class Employee
    {
        int empId;
        string name;
        double sal;
        public Employee()
        {
            
        }
        public Employee(int empId)
        {
            this.empId = empId;
        }
        public Employee(int empId, string name)
        {
            this.empId = empId;
            this.name = name;
        }
        public Employee(int empId, string name, double sal)
        {
            this.empId = empId;
            this.name = name;
            this.sal = sal;
        }
        public void Display()
        {
            Console.WriteLine($"Id: {empId}, Name: {name}, Salary: {sal}\n");
        }
    }
}
