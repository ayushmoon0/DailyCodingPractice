class UsingContinue
{
    static void Main(string[] args)
    {
        Console.WriteLine("Started");
        int val = 1;
        while (val<=20)
        {
            if(val%3==0)
            {
                val++;
                continue;
            }
            else
            { 
            }
            Console.Write(val+" ");
            val++;
        }
    }
}