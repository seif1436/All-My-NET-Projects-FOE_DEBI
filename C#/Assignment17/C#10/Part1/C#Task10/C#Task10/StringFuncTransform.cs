using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Task10
{

    public class StringFuncTransform
    {
        public static void Run()
        {
            Func<string, string> toUpper = s => s.ToUpper();
            Func<string, string> toLower = s => s.ToLower();

            string text = "Hello World";
            Console.WriteLine("Upper: " + toUpper(text));
            Console.WriteLine("Lower: " + toLower(text));
        }
    }

    // Q: What does this class demonstrate?
    // A: It demonstrates using Func<string,string> to apply string transformations like ToUpper and ToLower.


}
