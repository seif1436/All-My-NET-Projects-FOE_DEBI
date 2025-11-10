using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_9
{
    public enum Grades : short
    {
        F = 1,
        D,
        C,
        B,
        A
    }

    public class Question2
    {
        public static void Run()
        {
            Console.WriteLine("\nQuestion 2: Enum Grades with short type\n");

            foreach (Grades grade in Enum.GetValues(typeof(Grades)))
            {
                Console.WriteLine($"{grade} = {(short)grade}");
            }
        }
    }
}
