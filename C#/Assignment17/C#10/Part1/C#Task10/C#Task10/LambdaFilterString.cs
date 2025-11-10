using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Task10
{
    using System;
    using System.Collections.Generic;

    public class LambdaFilterString
    {
        public static void Run()
        {
            List<string> names = new List<string> { "Ali", "Ahmed", "Omar", "Sara" };

            List<string> filtered = names.FindAll(s => s.Length > 3);

            Console.WriteLine("Names with length > 3:");
            foreach (var name in filtered)
                Console.WriteLine(name);
        }
    }

    // Q: What does this class demonstrate?
    // A: It demonstrates using a lambda expression to filter a list of strings.

}
