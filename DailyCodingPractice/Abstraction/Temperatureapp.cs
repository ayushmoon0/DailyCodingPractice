using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Abstraction
{
    internal class TemperatureApp
    {
        static void Main(string[] args)
        { 
            Console.WriteLine("Enter temperature in Celcius: ");
            double cel= double.Parse(Console.ReadLine());
            Temperature temp = new Temperature();
            temp.SetCelsius(cel);
            if(cel<(-273.15))
            {
                Console.WriteLine("It is below Absolute Zero!!\nInvalid!!");
                return;
            }
            Console.WriteLine("Celsius: " + temp.GetCelsius()+" C");
            temp.ConvertFahrenheit();
        }
    }
    class Temperature
    {
        double celsius;
        public void SetCelsius(double val)
        {
            celsius = val;
        }
        public double GetCelsius()
        {
            return celsius;
        }
        public void ConvertFahrenheit()
        {
            double f = celsius * (9 / 5) + 32;
            Console.WriteLine("Fahrenheit: "+f.ToString("F2")+" F");
        }
    }
}
