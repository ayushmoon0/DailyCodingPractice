using System;
class Operation
{
    static void Main()
    {
        Console.WriteLine("Enter num1: ");
        int num1=int.Parse(Console.ReadLine());
        Console.WriteLine("Enter num2: ");
        int num2=int.Parse(Console.ReadLine());
        Console.WriteLine($"Addition = {num2+num1}");
        Console.WriteLine($"Subtraction = {num1+num2}");
        Console.WriteLine($"Multiplication = {num2*num1}");
        Console.WriteLine($"Division = {num1/num2}");
        Console.WriteLine($"Remainder = {num1%num2}");
    }
}