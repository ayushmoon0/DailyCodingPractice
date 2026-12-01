
namespace DailyCodingPractice.Encapsulation.Day6_static_Non_static
{
    internal class Employee
    {
        static string companyName;
        int empId;
        string empName;
        static Employee()
        {
            companyName = "NareshIT";
            Console.WriteLine("Static constructor is called.");
        }
        public Employee(int empId, string empName)
        {
            this.empId = empId;
            this.empName = empName;
            Console.WriteLine($"Non-static constructor is called for employee {empId}.");
        }
        void Display()
        {
            Console.WriteLine($"Id: {empId}, Name: {empName}, Company: {companyName}");
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Main method is called.");
            Employee e1 = new Employee(101,"Ravi");
            Employee e2 = new Employee(102, "Sita");
            Employee e3 = new Employee(103, "Kiran");
            e1.Display();
            e2.Display();
            e3.Display();
        }
    }
}