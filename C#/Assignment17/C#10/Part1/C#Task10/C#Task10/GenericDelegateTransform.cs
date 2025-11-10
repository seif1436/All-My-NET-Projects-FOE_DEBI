using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Task10
{

    public class GenericDelegateTransform
    {
        public delegate R Transform<T, R>(T input);

        public static void Run()
        {
            Transform<int, string> intToString = x => "Number: " + x;
            Transform<string, int> stringLength = s => s.Length;

            Console.WriteLine(intToString(42));
            Console.WriteLine("Length: " + stringLength("Hello"));
        }
    }

    // Q: What does this class demonstrate?
    // A: It demonstrates creating and using a generic delegate that transforms type T into type R.

}
