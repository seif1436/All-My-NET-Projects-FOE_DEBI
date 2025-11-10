using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Task10
{
    public class FuncSquareExample
    {
        public static void Run()
        {
            Func<int, int> square = x => x * x;
            Console.WriteLine("Square of 5: " + square(5));
        }
    }

    // Q: What does this class demonstrate?
    // A: It demonstrates using Func<int,int> to calculate the square of a number.

}
