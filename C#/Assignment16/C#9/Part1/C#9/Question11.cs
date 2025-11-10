using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_9
{
    internal class Question11
    {
        public static void Run()
        {
            Console.WriteLine($"Max(5, 9) = {Helper.Max(5, 9)}");
            Console.WriteLine($"Max(3.2, 7.8) = {Helper.Max(3.2, 7.8)}");
            Console.WriteLine($"Max(\"apple\", \"banana\") = {Helper.Max("apple", "banana")}");
        }
    }

    public static class Helper
    {
        public static T Max<T>(T a, T b) where T : IComparable<T>
        {
            return a.CompareTo(b) > 0 ? a : b;
        }
    }
}
