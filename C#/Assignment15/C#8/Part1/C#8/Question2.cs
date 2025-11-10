using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_8
{
    public class Calculator
    {
  
        public int Sum(int a, int b)
        {
            return a + b;
        }

    
        public int Sum(int a, int b, int c)
        {
            return a + b + c;
        }

        public double Sum(double a, double b)
        {
            return a + b;
        }
    }

    public class Question2
    {
        public static void Run()
        {
            Console.WriteLine("\nQuestion 2: Method Overloading (Calculator)\n");

            Calculator calc = new Calculator();

            
            Console.WriteLine($"Sum of two ints (5 + 7): {calc.Sum(5, 7)}");
            Console.WriteLine($"Sum of three ints (1 + 2 + 3): {calc.Sum(1, 2, 3)}");
            Console.WriteLine($"Sum of two doubles (2.5 + 3.7): {calc.Sum(2.5, 3.7)}");
        }
    }
}
// Question: How does method overloading improve code readability and reusability?
// Answer: It allows using the same method name for similar operations,
// making the code cleaner, easier to read, and more reusable.
