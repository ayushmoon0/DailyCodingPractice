class ArraySumAverage
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter size of Array: ");
        int size = int.Parse(Console.ReadLine());
        int[] arr=new int[size];
        Console.WriteLine("Enter Array Elements: ");
        for (int i = 0; i < size; i++)
        {
            arr[i] = int.Parse(Console.ReadLine());
        }
        int largest = arr[0];
        int smallest = arr[0];
        for (int i = 0; i < size; i++)
        {
            if (arr[i]<smallest)
            {
                smallest = arr[i];
            }
            if (arr[i]>largest)
            {
                largest = arr[i];
            }
        }
        Console.WriteLine("Largest="+largest);
        Console.WriteLine("Smallest=" + smallest);
    }
}