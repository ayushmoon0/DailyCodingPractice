namespace DailyCodingPractice.Encapsulation.Day4
{
    internal class Employee
    {
        static  string CompanyName;
        int EmpId;
        string EmpName;

        static void Main(string[] args)
        {
            CompanyName = "NareshIT";
            Employee e1 = new Employee();
            Employee e2 = new Employee();
            e1.EmpId = 101;
            e1.EmpName = "Ravi";
            Console.WriteLine("Company Name: " + CompanyName);
            Console.WriteLine("Employee Id: " + e1.EmpId);
            Console.WriteLine("Employee Id: " + e1.EmpName);
            Console.WriteLine("\nCompany Name: " + CompanyName);
            e2.EmpId = 102;
            e2.EmpName = "Sita";
            Console.WriteLine("Employee Id: " + e2.EmpId);
            Console.WriteLine("Employee Id: " + e2.EmpName);
        }
    }
}
