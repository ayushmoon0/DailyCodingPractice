using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Interface
{
    internal class IFlyableApp
    {
        static void Main(string[] args)
        {
            Duck duck = new Duck();
            duck.Fly();
            duck.Swim();
            ISwimmable sw = new Fish();
            sw.Swim();
        }
    }
    interface IFlyable
    {
        void Fly();
    }
    interface ISwimmable
    {
        void Swim();
    }
    class Duck:IFlyable,ISwimmable
    {
        public void Fly()
        {
            Console.WriteLine("Duck is flying.");
        }
        public void Swim()
        {
            Console.WriteLine("Duck is swimming.");
        }
    }
    class Fish:ISwimmable
    {
        public void Swim()
        {
            Console.WriteLine("Fish is swimming.");
        }
    }
}

