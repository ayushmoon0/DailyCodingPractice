using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Propertiess
{
    internal class CustomerApp
    {
        static void Main(string[] args)
        {
            Customer c1 = new Customer();
            Console.WriteLine("State: " + c1.State);
            Console.WriteLine("Enter a new State: ");
            string state = Console.ReadLine();
            c1.ChangeState(state);
            Console.WriteLine("State: " + c1.State);
            //c1.State = "kerala";      //Can't access private set property
        }
    }
    class Customer
    {
        string _state = "karnataka";
        public string State
        {
            get
            {
                return _state;
            }
            private set
            {
                _state = value;
            }
        }
        public void ChangeState(string s)
        {
            State = s;
        }
    }
}
