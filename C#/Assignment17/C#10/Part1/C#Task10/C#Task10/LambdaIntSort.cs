using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Task10
{

    public class LambdaIntSort
    {
        public static void SortLambda()
        {
            int[] numbers = { 5, 3, 8, 1 };
            Array.Sort(numbers, (a, b) => a.CompareTo(b));
            Console.WriteLine("Sorted with lambda expression: " + string.Join(", ", numbers));
        }
    }

    /*
    Question: How do lambda expressions enhance the expressiveness of mathematical computations in C#?
    Answer: Lambdas allow inline definition of operations, making code concise, readable, and flexible for different scenarios.
    */

}
