using System;
class Test
{
  static void Main()
  {
    while(true){
    Console.WriteLine("Enter Your Percentage: ");
    int per=int.Parse(Console.ReadLine());
    if(per>=90 && per<=100)
    {
      Console.WriteLine("Grade: A");
    }
    else if(per>=75 && per<90)
    {
      Console.WriteLine("Grade: B");
    }
    else if(per>=60 && per<75)
    {
      Console.WriteLine("Grade: C");
    }
    else if(per>=50 && per<60)
    {
      Console.WriteLine("Grade: D");
    }
    else
    {
      Console.WriteLine("Grade: F");
    }
    }
  }
}