using System;

namespace DailyCodingPractice.Abstraction
{
    internal class EmployeeApp
    {
        static void Main()
        {
            Console.WriteLine("Select Choice:");
            Console.WriteLine("1. Permanent");
            Console.WriteLine("2. Contract");

            int empType = int.Parse(Console.ReadLine());

            if (empType == 1)
            {
                Console.WriteLine("Enter Basic Salary:");
                int baseSal = int.Parse(Console.ReadLine());

                Console.WriteLine("Enter Allowance:");
                int allowance = int.Parse(Console.ReadLine());

                PermanentEmployee pe =
                    new PermanentEmployee(baseSal, allowance);

                Console.WriteLine("Employee Salary: " + pe.CalculateSalary());
            }
            else if (empType == 2)
            {
                Console.WriteLine("Enter Total Hours Worked:");
                int hour = int.Parse(Console.ReadLine());

                Console.WriteLine("Enter Hourly Rate:");
                int rate = int.Parse(Console.ReadLine());

                ContractEmployee ce =  new ContractEmployee(hour, rate);

                Console.WriteLine("Employee Salary: " + ce.CalculateSalary());
            }
            else
            {
                Console.WriteLine("Enter Valid Choice!!");
            }
        }
    }

    abstract class Employee
    {
        public abstract int CalculateSalary();
    }

    class PermanentEmployee : Employee
    {
        int baseSal;
        int allowance;

        public PermanentEmployee(int baseSal, int allowance)
        {
            this.baseSal = baseSal;
            this.allowance = allowance;
        }

        public override int CalculateSalary()
        {
            return baseSal + allowance;
        }
    }

    class ContractEmployee : Employee
    {
        int hour;
        int rate;

        public ContractEmployee(int hour, int rate)
        {
            this.hour = hour;
            this.rate = rate;
        }

        public override int CalculateSalary()
        {
            return hour * rate;
        }
    }
}