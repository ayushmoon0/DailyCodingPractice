using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Interface
{
    internal class EmployeeApp
    {
        static void Main(string[] args)
        {
            Manager m = new Manager("Ravi", 101, 40000, 5000);
            Developer dev = new Developer("Anita", 102, 30000, 10);
            m.DisplayDetails();
            dev.DisplayDetails();
        }
    }
    abstract class Employee
    {
        public string name;
        public int id;
        public virtual void DisplayDetails()
        {
            Console.Write($"{name} ({id})");
        }
        public abstract double CalculateSalary();
    }
    class Manager : Employee
    {
        int basic;
        int bonus;
        public Manager(string name,int id, int basic, int bonus)
        {
            this.name = name;
            this.id = id;
            this.basic = basic;
            this.bonus = bonus;
        }
        public override double CalculateSalary()
        {
            return basic + bonus;
        }
        public override void DisplayDetails()
        {
            Console.Write("Manager: ");
            base.DisplayDetails();
            Console.WriteLine($" Salary = {CalculateSalary()}");
        }
    }
    class Developer : Employee
    {
        int basic;
        int hour;
        public Developer(string name, int id, int basic, int hour)
        {
            this.name = name;
            this.id = id;
            this.basic = basic;
            this.hour = hour;
        }
        public override double CalculateSalary()
        {
            return basic + (hour * 200);
        }
        public override void DisplayDetails()
        {
            Console.Write("Developer: ");
            base.DisplayDetails();
            Console.WriteLine($" Salary = {CalculateSalary()}");
        }
    }
}
