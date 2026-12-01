using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Entities
{
    internal class Person
    {
        internal int id;
        internal string name;
        internal string address;
        internal long phone;

        public Person(int id, string name, string address, long phone)
        {
            this.id = id;
            this.name = name;
            this.address = address;
            this.phone = phone;
        }

        void Display()
        {
            Console.WriteLine("=======Persion Details=======");
            Console.WriteLine("Id \t:"+id);
            Console.WriteLine("Name \t:"+name);
            Console.WriteLine("Address :"+address);
            Console.WriteLine("Phohne \t:"+phone);
        }
        static void Main(string[] args)
        {
            Person p = new Person(101,"Ravi Kumar","Hyderabad",9876543210);
            p.Display();
        }
    }
}