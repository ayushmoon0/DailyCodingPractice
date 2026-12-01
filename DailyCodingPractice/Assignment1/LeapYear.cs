class LeapYear
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("Enter a year: ");
            int year = int.Parse(Console.ReadLine());
            if (year % 4 == 0 && year % 100 != 0)
            {
                Console.WriteLine("Leap Year: "+year);
            }
            else if (year % 100 == 0 && year % 400 == 0)
            {
                Console.WriteLine("Leap Year: "+ year);
            }
            else
            {
                Console.WriteLine("Not Leap!"+ year);
            }
        }
    }
}