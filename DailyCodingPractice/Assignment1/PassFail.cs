using System;
class GradeSystem
{
    static void Main()
    {
        Console.WriteLine("Enter Your Marks: ");
        int  marks=int.Parse(Console.ReadLine());
        if(marks>=50 && marks<=100)
        {
            Console.WriteLine($"Pass");
        }
        else
        {
            Console.WriteLine($"Fail");
        }
    }
}