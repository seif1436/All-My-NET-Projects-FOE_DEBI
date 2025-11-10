using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_9
{
    internal class Question7
    {
        public static void Run()
        {
            Console.WriteLine($"Size of default enum (int): {sizeof(int)} bytes");
            Console.WriteLine($"Size of Gender enum (byte): {sizeof(Gender)} bytes");

            Gender g = Gender.Male;
            Console.WriteLine($"Value: {g}, Underlying type: {Enum.GetUnderlyingType(typeof(Gender))}");
        }
    }

    enum Gender : byte
    {
        Male,
        Female,
        Other
    }
}

