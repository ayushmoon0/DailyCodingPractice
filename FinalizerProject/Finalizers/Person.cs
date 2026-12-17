using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalizerProject.Finalizers
{
    class PersonApp
    {
        static void Main(string[] args)
        {
            Principal pr = new Principal();
            Console.ReadLine();
        }
    }
    class Person
    {
        public Person()
        {
            Console.WriteLine("Person created.");
        }
        ~Person()
        {
            Console.WriteLine("Person Destroyed.");
        }
    }
    class Teacher:Person
    {
        public Teacher()
        {
            Console.WriteLine("Teacher Created.");
        }
        ~Teacher()
        {
            Console.WriteLine("Teacher Destroyed.");
        }
    }
    class Principal:Teacher
    {
        public Principal()
        {
            Console.WriteLine("Principal Created.");
        }
        ~Principal()
        {
            Console.WriteLine("Principal Destroyed.");
        }
    }
}
