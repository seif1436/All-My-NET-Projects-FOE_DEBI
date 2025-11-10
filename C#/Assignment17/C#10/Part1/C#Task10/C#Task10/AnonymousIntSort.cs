using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Task10
{

    public class AnonymousIntSort
    {
        public static void SortAnonymous()
        {
            int[] numbers = { 5, 3, 8, 1 };
            Array.Sort(numbers, delegate (int a, int b) { return a.CompareTo(b); });
            Console.WriteLine("Sorted with anonymous function: " + string.Join(", ", numbers));
        }
    }

    /*
    Question: How does the usage of anonymous functions differ from lambda expressions in terms of readability and efficiency?
    Answer: Anonymous functions allow inline logic like lambdas but are less concise; lambdas are shorter and often more readable.
    */

}
