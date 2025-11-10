using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_6
{
   
        public struct Point
        {
            public int X;
            public int Y;

            // 🔸 Constructor  (default)
            public Point()
            {
                X = 0;
                Y = 0;
            }

            // 🔸 Constructor بباراميترات
            public Point(int x, int y)
            {
                X = x;
                Y = y;
            }

            // 🔸 Override لـ ToString() علشان نطبع الشكل (X, Y)
            public override string ToString()
            {
                return $"({X}, {Y})";
            }
        }

        
        public static class Question1
        {
            public static void Run()
            {
                Console.WriteLine("=== Question 1 ===");

                
                Point p1 = new Point();
                Console.WriteLine("Default Point: " + p1.ToString());

               
                Console.Write("Enter X: ");
                int x = int.Parse(Console.ReadLine());

                Console.Write("Enter Y: ");
                int y = int.Parse(Console.ReadLine());

                Point p2 = new Point(x, y);
                Console.WriteLine("Parameterized Point: " + p2.ToString());
            }
        }
        // Why can't a struct inherit from another struct or class in C#?
        // - Structs are value types (stored on the stack), not reference types like classes.
        // - Allowing inheritance would require reference-type behavior, which breaks the value-type model.
        // - Each struct implicitly inherits from System.ValueType only, which itself inherits from object.
        // - This design keeps structs lightweight and efficient for performance.

  }


