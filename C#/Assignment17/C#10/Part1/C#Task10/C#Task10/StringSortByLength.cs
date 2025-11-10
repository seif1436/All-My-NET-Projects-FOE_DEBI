using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Task10
{
    public class StringSortByLength
    {
        public static void SortByLength()
        {
            string[] words = { "apple", "fig", "banana" };
            Array.Sort(words, (a, b) => a.Length.CompareTo(b.Length));
            Console.WriteLine("Strings sorted by length: " + string.Join(", ", words));
        }
    }

    /*
    Question: Why is it important to use a dynamic comparer function when sorting objects of various data types?
    Answer: It allows flexible sorting logic for any type without rewriting code for each type.
    */

}
