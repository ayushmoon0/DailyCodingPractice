using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.ConstructorOverloading.File1
{
    internal class RoomApp
    {
        static void Main(string[] args)
        {
            Room r1 = new Room();
            Console.WriteLine("R1 Details =>\n----------");
            r1.Display();
            Room r2 = new Room(201);
            Console.WriteLine("R2 Details =>\n----------");
            r2.Display();
            Room r3 = new Room(true);
            Console.WriteLine("R3 Details =>\n----------");
            r3.Display();
            Room r4 = new Room(201, true);
            Console.WriteLine("R4 Details =>\n----------");
            r4.Display();
        }
    }
    class Room
    {
        int roomNo;
        bool isAc;

        public Room()
        {
        }

        public Room(int roomNo)
        {
            this.roomNo = roomNo;
        }

        public Room(bool isAc)
        {
            this.isAc = isAc;
        }

        public Room(int roomNo, bool isAc)
        {
            this.roomNo = roomNo;
            this.isAc = isAc;
        }
        public void Display()
        {
            Console.WriteLine($"Room No: {roomNo}, AC: {isAc}\n");
        }
    }
}
