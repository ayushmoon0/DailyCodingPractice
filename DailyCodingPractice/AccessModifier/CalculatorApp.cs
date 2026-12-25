namespace DailyCodingPractice.AccessModifier
{
    class CalculatorApp
    {
        static void Main(string[] args)
        {
            CalculatorApp c1 = new CalculatorApp();
            Console.WriteLine("Addition => "+ c1.AddNumbers(4, 5));
            Console.WriteLine("Square => "+ c1.SquareNumbers(5));
            
        }
        public int AddNumbers(int a, int b)
        {
            return a + b;
        }
        int SquareNumbers(int n)
        {
            return n * n;
        }
    }
}