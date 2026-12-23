namespace DailyCodingPractice.RandomProb
{

    public class Distributor(int Id, string Name, string Product, string City, string Phone)
    {
        public int Id { get; init; } = Id;
        public string Name { get; set; } = Name;
        public string Product = Product;
        public string City { get; } = City;
        public string Phone { get; set; } = Phone;
    }

    internal class TestDistributor
    {
        static void Main()
        {
            Distributor obj = new Distributor(1001, "Ashok Industries", "Soaps", "Hyderabad", "2374 6666");
            Console.WriteLine("Distributor Id: " + obj.Id);
            Console.WriteLine("Distributor Name: " + obj.Name);
            Console.WriteLine("Distributing Product: " + obj.Product);
            Console.WriteLine("Distributor City: " + obj.City);
            Console.WriteLine("Distributor Phone: " + obj.Phone);
            Console.ReadLine();
        }
    }
}