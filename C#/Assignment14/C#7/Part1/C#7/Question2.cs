using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_7
{
    public class Calculator
    {
        // 1️⃣ Add two integers
        public int Sum(int a, int b)
        {
            return a + b;
        }

        // 2️⃣ Add three integers
        public int Sum(int a, int b, int c)
        {
            return a + b + c;
        }

        // 3️⃣ Add two doubles
        public double Sum(double a, double b)
        {
            return a + b;
        }
    }
    public class Question2
    {
        public static void Run()
        {
            Console.WriteLine("Question 2: Demonstrating Method Overloading\n");

            Calculator calc = new Calculator();

            // Test all overloads
            int sum1 = calc.Sum(5, 10);
            int sum2 = calc.Sum(3, 7, 2);
            double sum3 = calc.Sum(4.5, 6.7);

            Console.WriteLine(" Results of different Sum() overloads:");
            Console.WriteLine($"Sum(5, 10) = {sum1}");
            Console.WriteLine($"Sum(3, 7, 2) = {sum2}");
            Console.WriteLine($"Sum(4.5, 6.7) = {sum3}");
            /*
             * How does method overloading improve code readability and reusability?
            Method overloading improves readability by allowing methods with the same name 
                              to handle different input types or numbers of parameters.  
                              This makes code easier to understand and reuse, since you don't need to create 
                              different method names for similar operations (e.g., SumInt, SumDouble, etc.)
        }
            */
        }
    }
}
