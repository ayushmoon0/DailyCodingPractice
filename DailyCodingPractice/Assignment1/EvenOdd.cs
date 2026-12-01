using System;
class EvenOdd
{
    static void Main()
    {
        Console.WriteLine("Enter a Number: ");
        int num=int.Parse(Console.ReadLine());
        if(num%2==0)
        {
            Console.WriteLine("Even");
        }
        else
        {
            Console.WriteLine("Odd");
        }
    }
}
class Demo
{
    String name;
    int age;
    double salary;
    public Demo(string name, int age, double salary)
    {
        this.Name = name;
        this.Age = age;
        this.Salary = salary;
    }

    public string Name { get => name; set => name = value; }
    public int Age { get => age; set => age = value; }
    public double Salary { get => salary; set => salary = value; }
}