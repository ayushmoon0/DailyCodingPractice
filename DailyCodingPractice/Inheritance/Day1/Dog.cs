using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Inheritance.Day1
{
    internal class Animal
    {
        public void Eat()
        {
            Console.WriteLine("Animal is eating.");
        }
    }
    class Dog : Animal
    {
        public void Bark()
        {
            Console.WriteLine("Dog is barking");
        }
        static void Main(string[] args)
        {
            Dog d = new Dog();
            d.Eat();
            d.Bark();
            Animal a = new Animal();
            a.Eat();
            //a.Bark();       //(Calling Bark() on the Animal instance gives a compile-time error, so it is not accessible.)
        }
    }
}
