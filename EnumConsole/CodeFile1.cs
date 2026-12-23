using System.Runtime.Intrinsics.Arm;

namespace EnumConsole
{
    enum Days
    {
        Monday, Tuesday, Wednesday, Thursday, Friday
    }
    //public Days Day { get; set; }
    class DaysApp
    {
        static void Main(string[] args)
        {
            Days D = Days.Friday;
            foreach (object item in Enum.GetValues(typeof(Days)))
            {
                Console.WriteLine((int)item + "  " + item);
            }
            Console.WriteLine(D + " = " + (int)D);
            Console.WriteLine(Days.Monday.GetType());
            DaysApp obj = new();
            obj.GetType();
            Console.WriteLine(obj.GetType());
            Console.WriteLine(typeof(Days));
            Console.WriteLine(typeof(bool));
        }
    }
}