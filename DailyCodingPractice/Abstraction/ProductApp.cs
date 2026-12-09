using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Abstraction
{
    internal class ProductApp
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Product Name: ");
            string pName = Console.ReadLine();
            Console.WriteLine("Enter Product Price: ");
            double price = double.Parse(Console.ReadLine());
            Product pd = new Product(pName, price);
            pd.DisplayPrice();
        }
    }
    class Product
    {
        string name;
        double price;
        public Product(string name, double price)
        {
            this.name = name;
            this.price = price;
        }
        public void DisplayPrice()
        {
            double discountPrice=price-(price*0.1);
            Console.WriteLine($"\nProduct: {name}\nOriginal Price: Rs. {price}");
            Console.WriteLine("Pay after 10% discount: Rs "+discountPrice);
        }
    }
}
