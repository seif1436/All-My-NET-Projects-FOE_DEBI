using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Task10
{

    public class AnonymousMathOperation
    {
        public delegate int Operation(int x, int y);

        public static void Run()
        {
            Operation subtract = delegate (int a, int b) { return a - b; };
            Console.WriteLine("10 - 4 = " + subtract(10, 4));
        }
    }

    // Q: What does this class demonstrate?
    // A: It demonstrates using an anonymous method for a math operation with a delegate.

}
