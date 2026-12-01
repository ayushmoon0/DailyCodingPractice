class UsingBreak
{
    static void Main(string[] args)
    {
        int val = 10;
        while (val>0)
        {
            if(val==5)
            {
                break;
            }
            Console.WriteLine(val);
            val--;
        }
    }
}