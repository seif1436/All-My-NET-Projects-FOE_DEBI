using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_6
{
    public struct Point1
    {
        public int X;
        public int Y;

        // Constructor 1: Initializes X with a value, Y = 0
        public Point1(int x)
        {
            X = x;
            Y = 0;
        }

        // Constructor 2: Initializes both X and Y with specific values
        public Point1(int x, int y)
        {
            X = x;
            Y = y;
        }

        public void Display()
        {
            Console.WriteLine($"Point = ({X}, {Y})");
        }
    }

    public static class Question4
    {
        public static void Run()
        {
            // Using first constructor (only X)
            Point1 p1 = new Point1(5);
            p1.Display();  // Output: (5, 0)

            // Using second constructor (X and Y)
            Point1 p2 = new Point1(10, 20);
            p2.Display();  // Output: (10, 20)

            // Using default constructor 
            Point1 p3 = new Point1();
            p3.Display();  // Output: (0, 0)
        }
    }
    // Question: what is constructors in structs?
    // Constructors in structs are special methods used to initialize fields when a struct is created.
    // Structs can have parameterized constructors but not explicit default constructors.

}
