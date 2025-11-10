using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Task10
{

    public class MathOperationDelegate
    {
        public delegate int MathOperation(int a, int b);

        public static void Run()
        {
            MathOperation add = (x, y) => x + y;
            MathOperation multiply = (x, y) => x * y;

            Console.WriteLine("Add: " + add(5, 3));
            Console.WriteLine("Multiply: " + multiply(5, 3));
        }
    }

    // Q: What does this class demonstrate?
    // A: It demonstrates defining a custom delegate for math operations on two integers.

}
