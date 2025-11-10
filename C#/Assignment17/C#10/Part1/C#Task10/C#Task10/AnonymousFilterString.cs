using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Task10
{

    public class AnonymousFilterString
    {
        public static void Run()
        {
            List<string> names = new List<string> { "Ali", "Ahmed", "Omar", "Sara" };

            List<string> filtered = names.FindAll(delegate (string s) { return s.StartsWith("A"); });

            Console.WriteLine("Names starting with A:");
            foreach (var name in filtered)
                Console.WriteLine(name);
        }
    }

    // Q: What does this class demonstrate?
    // A: It demonstrates using an anonymous method to filter a list of strings.

}
