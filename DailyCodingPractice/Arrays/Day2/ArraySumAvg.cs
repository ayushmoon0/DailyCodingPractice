class ArraySumAvg
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter Array size:");
        int size=int.Parse(Console.ReadLine());
        int[] arr = new int[size];
        Console.WriteLine("Enter Array Elements:");
        for (int i = 0; i < size; i++)
        {
            arr[i] = int.Parse(Console.ReadLine());
        }
        int sum = 0;
        for (int i = 0; i < size; i++)
        {
            sum += arr[i];
        }
        Console.WriteLine("Sum of All Elements = "+sum);
        Console.WriteLine("Average = "+(sum/size));
    }
}