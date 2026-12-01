class EleOccurrence
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter Size of Array: ");
        int size = int.Parse(Console.ReadLine());
        int[] arr = new int[size];
        Console.WriteLine("Enter elements in Array:");
        for (int i = 0; i < size; i++)
        {
            arr[i] = int.Parse(Console.ReadLine());
        }
        Console.WriteLine("Enter element to search:");
        int searchEle = int.Parse(Console.ReadLine());
        int c = 0;
        for (int i = 0; i < size; i++)
        {
            if (arr[i]==searchEle)
            {
                c++;
            }
        }
        Console.WriteLine($"{searchEle} Found {c} times");
    }
}