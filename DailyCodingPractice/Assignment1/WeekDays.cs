using System;
class WeekDays
{
    static void Main()
    {
        while(true){
        Console.WriteLine("Enter value between 1-7: ");
        int val=int.Parse(Console.ReadLine());
        switch(val)
        {
            case 1:
            Console.WriteLine("Monday");
            break;
            case 2: 
            Console.WriteLine("Tuesday");
            break;
            case 3:
            Console.WriteLine("Wednesday");
            break;
            case 4: 
            Console.WriteLine("Thursday");
            break;
            case 5: 
            Console.WriteLine("Friday");
            break;
            case 6:
            Console.WriteLine("Satursday");
            break;
            case 7: 
            Console.WriteLine("Sunday");
            break;
            default:
            Console.WriteLine("Invalid Input!");
            break;
        }
    }
    }
}