using System;
class Increament
{
    static void Main()
    {
        int a=100;
        a+=5;
        Console.WriteLine($"a = {a} \t//a value increased by 5");
        a-=5;
        Console.WriteLine($"a = {a} \t//a value reduced by 5");
        a*=5;
        Console.WriteLine($"a = {a} \t//a value multiplied by 5");
        a/=5;
        Console.WriteLine($"a = {a} \t//a value divided by 5");
        a%=5;
        Console.WriteLine($"a = {a} \t//It is the Remainder");
    }
}