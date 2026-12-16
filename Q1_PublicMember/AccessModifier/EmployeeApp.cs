using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace Q1_PublicMember.AccessModifier
{
    internal class EmployeeApp
    {
        static void Main(string[] args)
        {
            Manager mgr = new Manager();
            mgr.SetAndShowName();
            //mgr.empName;          //Inaccessible due to its protection level
        }
    }
    class Employee
    {
        protected string empName;
    }
    class Manager:Employee
    {
        public void SetAndShowName()
        {
            empName = "Amit";
            Console.WriteLine("Employee Name: "+empName);
        }
    }
}
