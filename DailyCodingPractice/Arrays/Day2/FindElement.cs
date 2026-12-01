using System;
class FindElement
{
    static void Main()
    {
        Console.WriteLine("Enter Size of Array") ;
        int size = int.Parse(Console.ReadLine());
        int[] arr = new int[size];
        Console.WriteLine("Enter elements in Array:");
        for (int i = 0; i < size; i++)
        {
            arr[i] = int.Parse(Console.ReadLine());
        }
        bool found = false;
        Console.WriteLine("Enter element to Search:");
        int searchEle=int.Parse(Console.ReadLine());
        for (int i = 0; i < size; i++)
        {
            if (arr[i] == searchEle)
            {
                found = true;
                Console.WriteLine($"{arr[i]} Found at Index: {i}");
                break;
            }
        }
        if(found==false)
        {
            Console.WriteLine($"{searchEle} Not Exits in Array!");
        }
    }
}