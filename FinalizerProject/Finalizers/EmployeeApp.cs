using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace FinalizerProject.Finalizers
{
    internal class EmployeeApp
    {
        static void Main(string[] args)
        {
            Employee e1 = new Employee("Ravi");
            Employee e2 = new Employee("Sita");
            Employee e3 = new Employee("Kiran");
            e1 = null;
            e2 = null;
            GC.Collect();
            Console.ReadLine();

        }
    }
    class Employee
    {
        string name;
        public Employee(string name)
        {
            this.name = name;
            Console.WriteLine($"{name} Created");
        }
        ~Employee()
        {
            Console.WriteLine($"{name} Destroyed.");
        }
    }
}
