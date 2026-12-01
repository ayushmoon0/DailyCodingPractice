using System;
class DoubleValueCalci
{
    static void Main()
    {
        while(true)
        {
        Console.WriteLine("Enter 2 Values: ");
        double v1=double.Parse(Console.ReadLine());
        double v2=double.Parse(Console.ReadLine());
        Console.WriteLine("Enter Operator: ('+','-','*','/','%')");
        //char ch=Console.ReadKey();
        char ch=Convert.ToChar(Console.ReadLine());
        switch(ch)
        {
            case '+':
                Console.WriteLine("Addition: "+(v1+v2));
                break;
            case '-':
                Console.WriteLine("Subtraction: "+(v1-v2));
                break;
            case '*':
                Console.WriteLine("Multiplication: "+(v1*v2));
                break;
            case '/':
                {
                    if(v2==0)
                    {
                        Console.WriteLine("Can't Divide by '0'");
                    }
                    else
                    {
                        Console.WriteLine("Division: "+(v1/v2));
                    }
                }
                break;
                case '%':
                    Console.WriteLine("Remainder: "+(v1%v2));
                    break;
                default:
                    Console.WriteLine("Invalid Input! :(");
                    break;
        }
            
        }
    }
}