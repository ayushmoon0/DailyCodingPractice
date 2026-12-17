using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalizerProject.Finalizers
{
    internal class BookApp
    {
        static void Main(string[] args)
        {
            Book b1 = new Book();
            Book b2 = new Book();
            Book b3 = new Book();
            Console.ReadLine();
        }
    }
    class Book
    {
        public Book()
        {
            Console.WriteLine("Book Created");
        }
        ~Book()
        {
            Console.WriteLine("Book Destroyed");
        }
    }
}
