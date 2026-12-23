using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.RandomProb
{
    public class Employee
    {
        int? _Id;
        string? _Name, _Job;
        double? _Salary;
        bool? _Status;

        public Employee(int Id)
        {
            _Id = Id;
            _Name = "Nicholas";
            _Job = "Manager";
            _Salary = 50000.00;
            _Status = true;
        }
        public object? this[int Index]
        {
            get
            {
                if (Index == 1)
                    return _Id;
                else if (Index == 2)
                    return _Name;
                else if (Index == 3)
                    return _Job;
                else if (Index == 4)
                    return _Salary;
                else if (Index == 5)
                    return _Status;
                else
                    return null;
            }
            set
            {
                if (Index == 2)
                    _Name = (string?)value;
                else if (Index == 3)
                    _Job = (string?)value;
                else if (Index == 4)
                    _Salary = (double?)value;
                else if (Index == 5)
                    _Status = (bool?)value;
            }
        }
        public object? this[string Key]
        {
            get
            {
                if (Key.ToUpper() == "ID")
                    return _Id;
                else if (Key.ToUpper() == "NAME")
                    return _Name;
                else if (Key.ToUpper() == "JOB")
                    return _Job;
                else if (Key.ToUpper() == "SALARY")
                    return _Salary;
                else if (Key.ToUpper() == "STATUS")
                    return _Status;
                else
                    return null;
            }
            set
            {
                if (Key.ToLower() == "name")
                    _Name = (string?)value;
                else if (Key.ToLower() == "job")
                    _Job = (string?)value;
                else if (Key.ToLower() == "salary")
                    _Salary = (double?)value;
                else if (Key.ToLower() == "status")
                    _Status = (bool?)value;
            }
        }
    }

    internal class TestEmployee
    {
        static void Main()
        {
            Employee Emp = new Employee(1005);
            Console.WriteLine("Employee ID: " + Emp[1]);
            Console.WriteLine("Employee Name: " + Emp[2]);
            Console.WriteLine("Employee Job: " + Emp[3]);
            Console.WriteLine("Employee Salary: " + Emp[4]);
            Console.WriteLine("Employee Status: " + Emp[5]);
            Console.WriteLine();

            Emp["Id"] = 1010; //Can't be assigned with a new value, because we have not defined setter for ID
            Emp[3] = "Sr. Manager";
            Emp["Salary"] = 75000.00;

            Console.WriteLine("Employee ID: " + Emp["Id"]);
            Console.WriteLine("Employee Name: " + Emp["name"]);
            Console.WriteLine("Employee Job: " + Emp["JOB"]);
            Console.WriteLine("Employee Salary: " + Emp["SaLaRy"]);
            Console.WriteLine("Employee Status: " + Emp["Status"]);
            Console.ReadLine();
        }
    }
}

          
