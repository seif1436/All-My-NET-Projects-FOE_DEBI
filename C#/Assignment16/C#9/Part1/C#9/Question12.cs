using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_9
{
    internal class Question12
    {
        public static void Run()
        {
            int[] numbers = { 1, 2, 3, 2, 4 };
            Console.WriteLine("Before (int): " + string.Join(", ", numbers));
            Helper2<int>.ReplaceArray(numbers, 2, 9);
            Console.WriteLine("After (int): " + string.Join(", ", numbers));

            string[] words = { "apple", "banana", "apple" };
            Console.WriteLine("\nBefore (string): " + string.Join(", ", words));
            Helper2<string>.ReplaceArray(words, "apple", "grape");
            Console.WriteLine("After (string): " + string.Join(", ", words));
        }
    }

    public static partial class Helper2<T>
    {
        public static void ReplaceArray(T[] array, T oldValue, T newValue)
        {
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] != null && array[i]!.Equals(oldValue))
                {
                    array[i] = newValue;
                }
            }
        }
    }
}
