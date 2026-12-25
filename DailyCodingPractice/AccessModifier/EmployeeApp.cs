using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace DailyCodingPractice.AccessModifier
{
    class EmployeeApp: Employee
    {
        static void Main(string[] args)
        {
            EmployeeApp e1 = new EmployeeApp();
            Console.WriteLine("Name: "+e1.GetName());
            Console.WriteLine("Salary: "+e1.GetSalary());
            e1.ShowCompany();
        }
    }
    class Employee
    {
        protected string GetName()
        {
            return "Ravi";
        }
        internal int GetSalary()
        {
            return 25000;
        }
        public void ShowCompany()
        {
            Console.WriteLine("Company: NareshIT");
        }
    }

}
