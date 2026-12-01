
namespace DailyCodingPractice.Encapsulation.Day4
{
    internal class Product
    {
        static int totalProducts;
        int productId;

        public Product()
        {
            productId = 101;
            totalProducts++;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Total Products before creating instances : "+totalProducts);
            Product p1 = new Product();
            Product p2 = new Product();
            Product p3 = new Product();
            Console.WriteLine("Total Products before creating instances : "+totalProducts);
        }
    }
}
