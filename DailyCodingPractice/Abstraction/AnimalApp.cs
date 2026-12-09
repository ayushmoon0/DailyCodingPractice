using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace DailyCodingPractice.Abstraction
{
    internal class AnimalApp
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Animal (Dog/Cat/Cow): ");
            string animal = Console.ReadLine();
            if(animal=="Dog" || animal == "dog")
            {
                Dog dog = new Dog();
                dog.MakeSound();
            }
            else if(animal=="Cat" || animal == "cat")
            {
                Cat cat = new Cat();
                cat.MakeSound();
            }
            else if(animal=="Cow" || animal == "cow")
            {
                Cow cow = new Cow();
                cow.MakeSound();
            }
            else
            {
                Console.WriteLine("Invalid Choice!!");
            }
        }
    }
    abstract class Animal
    {
        public abstract void MakeSound();
    }
    class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Dog says: Woof Woof!!");
        }
    }
    class Cat : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Cat says: Meow Meow!!");
        }
    }
    class Cow : Animal 
    {
        public override void MakeSound()
        {
            Console.WriteLine("Cow says: Hamba Hamba!!");
        }
    }
}
