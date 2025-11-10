using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Task10
{
    public class ActionPrintString
    {
        public static void Run()
        {
            Action<string> print = s => Console.WriteLine("Message: " + s);
            print("Hello Action!");
        }
    }

    // Q: What does this class demonstrate?
    // A: It demonstrates using Action<string> to print a string message without returning a value.

}
