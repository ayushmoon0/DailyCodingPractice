using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Inheritance.Day2
{
    internal class Patient
    {
        static void Main(string[] args)
        {
            Hospital h1 = new Hospital();
            h1.AcceptPatientData();
            h1.AcceptHospitalData();
            Console.WriteLine("\n=========Patient Details=========");
            h1.DisplayPatientData();
            h1.DisplayHospitalData();
        }
        public int pId;
        public string name;
        public int age;
        public void AcceptPatientData()
        {
            Console.WriteLine("Enter ID: ");
            pId = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Name: ");
            name = Console.ReadLine();
            Console.WriteLine("Enter Age: ");
            age = int.Parse(Console.ReadLine());
        }
        public void DisplayPatientData()                                                                              //NOT required to call
        {
            Console.WriteLine($"Patient ID: {pId}\nName: {name}\nAge: {age}");
        }
    }
    class Hospital : Patient
    {
        public string Hname;
        public int roomNo;
        public string assignDr;
        public void AcceptHospitalData()
        {
            Console.WriteLine("Enter Hospital Name: ");
            Hname = Console.ReadLine();
            Console.WriteLine("Enter roomNo: ");
            roomNo = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Assigned Doctor: ");
            assignDr = Console.ReadLine();
        }
        public void DisplayHospitalData()
        {
            Console.WriteLine($"Hospital Name: {Hname}\nRoom No.: {roomNo}\nAssigned Doctor: {assignDr}");
        }
    }
}
