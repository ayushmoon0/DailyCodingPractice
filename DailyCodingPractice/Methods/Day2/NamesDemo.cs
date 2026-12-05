using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Methods.Day2
{
    internal class NamesDemo
    {
        void ShowNames(params object[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine(arr[i]);
            }
        }
        static void Main(string[] args)
        {
            NamesDemo obj = new NamesDemo();
            obj.ShowNames("Ravi", "Sita");
            obj.ShowNames("Anil", "Kiran", "Meena", "Raju",1,true);
        }
    }
}
