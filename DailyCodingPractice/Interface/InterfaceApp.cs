namespace DailyCodingPractice.Interface
{
    internal class InterfaceApp
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter product name:");
            string name = Console.ReadLine();
            Console.WriteLine("Enter Price:");
            double price = double.Parse(Console.ReadLine());
            Laptop lp = new Laptop(name, price);
            Console.WriteLine($"Discount: {lp.GetDiscount(price)}");
            Console.WriteLine($"Final Price: {lp.FinalPrice()}");
        }
    }
    interface IDiscount
    {
        double GetDiscount(double price);
    }
    abstract class Product
    {
        public string name;
        public double price;
        abstract public double FinalPrice();
    }
    sealed class Laptop : Product, IDiscount
    {
        public Laptop(string name, double price)
        {
            this.name = name;
            this.price = price;
        }
        public override double FinalPrice()
        {
            return price - GetDiscount(price);
        }
        public double GetDiscount(double price)
        {
            return price * 0.1;
        }
    }
}
