using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Task10
{
    public class SortingTwoDescending
    {
        public static void SortDescending()
        {
            int[] nums = { 5, 2, 9, 1 };
            Array.Sort(nums, (a, b) => b.CompareTo(a));
            Console.WriteLine("Descending: " + string.Join(", ", nums));
        }
    }

    /*
    Question: How do lambda expressions improve readability and flexibility?
    Answer: Lambda expressions allow inline definition of logic, making code concise, readable, and easily adaptable.
    */

}
