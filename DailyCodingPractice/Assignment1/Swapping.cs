using System;
class Swapping
{
    static void Main()
    {
        Console.WriteLine("Enter a num1: ");
        int num1=int.Parse(Console.ReadLine());
        Console.WriteLine("Enter a num2: ");
        int num2=int.Parse(Console.ReadLine());
        
        Console.WriteLine($"Entered Values: \nnum1 = {num1}\nnum2 = {num2}");
        num1=num1+num2;
        num2=num1-num2;
        num1=num1-num2;
        Console.WriteLine($"Swapped Values: \nnum1 = {num1}\nnum2 = {num2}");
    }
}