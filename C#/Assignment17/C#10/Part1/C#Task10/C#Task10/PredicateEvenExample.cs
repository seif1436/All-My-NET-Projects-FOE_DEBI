using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Task10
{

    public class PredicateEvenExample
    {
        public static void Run()
        {
            Predicate<int> isEven = n => n % 2 == 0;

            Console.WriteLine("4 is even? " + isEven(4));
            Console.WriteLine("7 is even? " + isEven(7));
        }
    }

    // Q: What does this class demonstrate?
    // A: It demonstrates using Predicate<int> to check if a number is even.

}
