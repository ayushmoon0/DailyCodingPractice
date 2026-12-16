using System;
using System.Collections.Generic;
using System.Text;

namespace Q1_PublicMember.AccessModifier
{
    internal class ProductApp
    {
        static void Main(string[] args)
        {
            //Product p = new Product();      //inaccessible due to its protection level
            Product p = new Product();
        }
    }
    class Product
    {
        public Product()
        {
            Console.WriteLine("Product Object Created.");
        }

    }
}
