using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Task10
{

    public class GenericSwap
    {
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }

        public static void Demo()
        {
            int x = 5, y = 10;
            Console.WriteLine($"Before Swap: x={x}, y={y}");
            Swap(ref x, ref y);
            Console.WriteLine($"After Swap: x={x}, y={y}");
        }
    }

    /*
    Question: Why is the use of generic methods beneficial when creating utility functions like Swap?
    Answer: Generic methods allow the same function to work with any data type, reducing code duplication and increasing reusability.
    */

}
