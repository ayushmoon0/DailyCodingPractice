namespace DailyCodingPractice.Methods.Day1 {
class NonValRetPar
{
    void Test1()
    {
        Console.WriteLine("Non-value returning method without parameters");
        int x = 5;
        for (int i = 1; i < 10; i++)
        {
            Console.WriteLine($"{x} * {i} = {x*i}");
        }
    }

    static void Main(string[] args)
    {
        NonValRetPar nvr = new NonValRetPar();
        nvr.Test1();
    }
}
}