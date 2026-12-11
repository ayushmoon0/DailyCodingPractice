using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Interface.InterfaceFile2
{
    internal class EmployeeApp
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Monthly Salary: ");
            int salary = int.Parse(Console.ReadLine());
            FullTimeEmployee fte = new FullTimeEmployee(salary);
            fte.CalculateSalary();
        }
    }
    interface IEmployee
    {
        void CalculateSalary();
    }
    class FullTimeEmployee:IEmployee
    {
        int salary;

        public FullTimeEmployee(int salary)
        {
            this.salary = salary;
        }
        public void CalculateSalary()
        {
            Console.WriteLine("Annual Salary: "+salary*12);
        }
    }
}
