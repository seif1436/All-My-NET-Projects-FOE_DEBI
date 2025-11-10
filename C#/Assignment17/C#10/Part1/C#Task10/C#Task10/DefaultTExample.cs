using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Task10
{

    public class DefaultValueExample
    {
        public static T GetDefault<T>()
        {
            return default(T);
        }

        public static void Demo()
        {
            int defaultInt = GetDefault<int>();
            string defaultString = GetDefault<string>();
            Console.WriteLine($"Default int: {defaultInt}");
            Console.WriteLine($"Default string: {defaultString ?? "null"}");
        }
    }

    /*
    Question: Why is the default(T) keyword crucial in generic programming?
    Answer: It provides a way to get the default value of any type, handling value and reference types correctly without knowing the type at compile time.
    */

}
