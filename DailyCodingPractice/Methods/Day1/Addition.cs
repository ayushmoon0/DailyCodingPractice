namespace DailyCodingPractice.Methods.Day1
{
    class Addition
    {
        void AddNumbers(int a, int b)
        {
            Console.WriteLine($"Addition: {a}+{b} = {(a + b)}");
        }
        static void Main(string[] args)
        {
            Addition add = new Addition();
            add.AddNumbers(4, 3);
        }
    }
}