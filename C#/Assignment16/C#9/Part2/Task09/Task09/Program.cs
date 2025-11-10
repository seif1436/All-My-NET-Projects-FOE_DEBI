using System;
using System.Collections.Generic;
using System.Linq;

namespace GenericTasks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ---------- Problem 1: Reverse Array ----------
            int[] numbers = { 1, 2, 3, 4, 5 };
            string[] fruits = { "Apple", "Banana", "Cherry" };

            var reversedNums = ArrayHelper.ReverseArray(numbers);
            var reversedFruits = ArrayHelper.ReverseArray(fruits);

            Console.WriteLine("🔄 Reversed Numbers: " + string.Join(" | ", reversedNums));
            Console.WriteLine("🔄 Reversed Fruits: " + string.Join(" | ", reversedFruits));

            // ---------- Problem 2: Generic Stack ----------
            var stack = new GenericStack<string>();
            stack.Push("First");
            stack.Push("Second");
            stack.Push("Third");

            Console.WriteLine($"\n📦 Stack Count: {stack.Count}");
            Console.WriteLine($"Top Element: {stack.Peek()}");
            Console.WriteLine($"Popped: {stack.Pop()}");
            Console.WriteLine($"Stack Count After Pop: {stack.Count}");

            // ---------- Problem 3: Swap Elements ----------
            int[] data = { 10, 20, 30, 40 };
            Console.WriteLine("\nBefore Swap: " + string.Join(", ", data));
            ArrayTools.Swap(data, 0, 2);
            Console.WriteLine("After Swap: " + string.Join(", ", data));

            // ---------- Problem 4: Find Maximum ----------
            double[] grades = { 88.5, 92.3, 76.9, 95.4 };
            string[] names = { "Ali", "Ziad", "Sara", "Omar" };

            Console.WriteLine($"\n🏆 Highest Grade: {MaxFinder.FindMax(grades)}");
            Console.WriteLine($"🏆 Last Alphabetically: {MaxFinder.FindMax(names)}");
        }
    }

    // ---------- Problem 1 ----------
    public static class ArrayHelper
    {
        public static T[] ReverseArray<T>(T[] source)
        {
            if (source == null || source.Length == 0)
                return Array.Empty<T>();

            T[] result = new T[source.Length];
            for (int i = 0; i < source.Length; i++)
                result[i] = source[source.Length - i - 1];
            return result;
        }
    }

    // ---------- Problem 2 ----------
    public class GenericStack<T>
    {
        private readonly List<T> _data = new();

        public int Count => _data.Count;
        public bool IsEmpty => _data.Count == 0;

        public void Push(T item)
        {
            _data.Add(item);
        }

        public T Pop()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Stack is empty. Nothing to pop!");

            var top = _data[^1]; // ^1 = last element
            _data.RemoveAt(_data.Count - 1);
            return top;
        }

        public T Peek()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Stack is empty. Nothing to peek!");
            return _data[^1];
        }
    }

    // ---------- Problem 3 ----------
    public static class ArrayTools
    {
        public static void Swap<T>(T[] array, int first, int second)
        {
            if (array == null || first < 0 || second < 0 ||
                first >= array.Length || second >= array.Length)
            {
                Console.WriteLine("⚠️ Invalid indices for swapping.");
                return;
            }

            (array[first], array[second]) = (array[second], array[first]);
        }
    }

    // ---------- Problem 4 ----------
    public static class MaxFinder
    {
        public static T FindMax<T>(T[] array) where T : IComparable<T>
        {
            if (array == null || array.Length == 0)
                throw new ArgumentException("Array must contain at least one element.");

            T max = array[0];
            for (int i = 1; i < array.Length; i++)
                if (array[i].CompareTo(max) > 0)
                    max = array[i];

            return max;
        }
    }
}
