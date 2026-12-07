namespace DailyCodingPractice
{
    class Vehicle
    {
        public string make;
        public string model;
        public int year;
        public double price;
        public Vehicle(string make, string model, int year, double price)
        {
            this.make = make;
            this.model = model;
            this.year = year;
            this.price = price;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Make : {make}\nModel : {model}\nYear : {year}\nPrice : {price}");
        }
    }
    class Car : Vehicle
    {
        public int noOfDoors;
        public Car(string make, string model, int year, double price, int
       noOfDoors) : base(make, model, year, price)
        {
            this.noOfDoors = noOfDoors;
        }
        public override void DisplayInfo()
        {
            Console.WriteLine("Car Details");
            base.DisplayInfo();
            Console.WriteLine($"Number of Doors : {noOfDoors}\n");
        }
    }
    class MotorCycle : Vehicle
    {
        public string type;
        public MotorCycle(string make, string model, int year, double price, string
       type) : base(make, model, year, price)
        {
            this.type = type;
        }
        public override void DisplayInfo()
        {
            Console.WriteLine("Motorcycle Details");
            base.DisplayInfo();
            Console.WriteLine($"Type : {type}\n");
        }
    }
    class Truck : Vehicle
    {
        public double payloadCapacity;

        public Truck(string make, string model, int year, double price, double payloadCapacity) : base(make, model, year, price)
        {
            this.payloadCapacity = payloadCapacity;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("Truck Details");
            base.DisplayInfo();
            Console.WriteLine($"Payload Capacity : {payloadCapacity} tons");
        }
    }
    class TestApp
    {
        static void Main()
        {
            Car c = new Car("Toyota", "Corolla", 2023, 2000000, 4);
            MotorCycle m = new MotorCycle("Honda", "Shine", 2022, 90000, "Sports");
            Truck t = new Truck("Tata", "Prima", 2021, 3500000, 18);
            Console.WriteLine("----- Vehicle Information -----\n");
            c.DisplayInfo();
            m.DisplayInfo();
            t.DisplayInfo();
        }
    }
}