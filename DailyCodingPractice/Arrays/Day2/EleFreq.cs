using System;
class EleFreq
{
    static void Main()
    {
        int size = int.Parse(Console.ReadLine());
        int[] arr = new int[size];
        for (int i = 0; i < size; i++)
        {
            arr[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("Element  Occurrence");
        for (int i = 0; i < size; i++)
        {
            int c = 1;
            bool v = false;

            for (int j = 0; j < size; j++)
            {
                if (arr[i] == arr[j] && i < j)
                    c++;

                if (arr[i] == arr[j] && i > j)
                {
                    v = true;
                    break;
                }
            }
            if (!v)
                Console.WriteLine(arr[i] +"\t"+ c);
        }
    }
}