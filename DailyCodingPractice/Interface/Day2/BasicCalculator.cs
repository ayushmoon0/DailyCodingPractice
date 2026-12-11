namespace DailyCodingPractice.Interface.InterfaceFile2
{

    interface IBasicCalculator
    {
        public int Add();
        public int Subtract();

    }
    class BasicCalculator : IBasicCalculator
    {
        int a;
        int b;
        public BasicCalculator(int a, int b)
        {
            this.a = a;
            this.b = b;

        }
        public int Add()
        {
            return a + b;
        }
        public int Subtract()
        {
            return a - b;
        }
        static void Main()
        {
            Console.WriteLine("Enter first number: ");
            int n = int.Parse(Console.ReadLine());
            int n1 = int.Parse(Console.ReadLine());
            BasicCalculator b = new BasicCalculator(n, n1);
            Console.WriteLine("Sum: " + b.Add());
            Console.WriteLine("Sub: " + b.Subtract());

        }
    }

}