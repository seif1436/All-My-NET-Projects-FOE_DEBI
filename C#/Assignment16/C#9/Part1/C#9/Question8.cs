using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_9
{
    internal class Question8
    {
        public static void Run()
        {
            double c = 25;
            double f = Utility.CelsiusToFahrenheit(c);
            Console.WriteLine($"{c}°C = {f}°F");

            double backToC = Utility.FahrenheitToCelsius(f);
            Console.WriteLine($"{f}°F = {backToC}°C");
        }
    }

    public static class Utility
    {
        public static double CelsiusToFahrenheit(double celsius)
            => (celsius * 9 / 5) + 32;

        public static double FahrenheitToCelsius(double fahrenheit)
            => (fahrenheit - 32) * 5 / 9;
    }
}

