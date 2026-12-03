using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Inheritance.Day2
{
    internal class VoterDetail
    {
        static void Main(string[] args)
        {
            Voter v1 = new Voter();
            v1.AcceptCitizenData();
            v1.AcceptVoterData();
            Console.WriteLine("\n======Voter Details======");
            v1.DisplayCitizenData();
            v1.DisplayVoterData();
        }
    }
    class Citizen
    {
        public string name;
        public string addharNo;
        public string address;
        public void AcceptCitizenData()
        {
            Console.WriteLine("Enter Name: ");
            name = Console.ReadLine();
            Console.WriteLine("Enter Adhar No.: ");
            addharNo = Console.ReadLine();
            Console.WriteLine("Enter Address: ");
            address = Console.ReadLine();
        }
        public void DisplayCitizenData()
        { 
            Console.WriteLine($"Name: {name}\nAdhar Number: {addharNo}\nAddress: {address}");
        }
    }
    class Voter:Citizen
    {
        public string voterId;
        public string pollingBooth;
        public void AcceptVoterData()
        {
            Console.WriteLine("Enter Voter ID: ");
            voterId = Console.ReadLine();
            Console.WriteLine("Enter Polling Booth: ");
            pollingBooth = Console.ReadLine();
        }
        public void DisplayVoterData()
        {
            Console.WriteLine($"Voter ID: {voterId}\nPolling Booth: {pollingBooth}");
        }
    }
}
