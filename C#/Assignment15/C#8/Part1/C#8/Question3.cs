using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_8
{
    public class Parent
    {
        public int X { get; set; }
        public int Y { get; set; }

      
        public Parent(int x, int y)
        {
            X = x;
            Y = y;
            Console.WriteLine($"Parent constructor called → X = {X}, Y = {Y}");
        }
    }

    
    public class Child : Parent
    {
        public int Z { get; set; }

     
        public Child(int x, int y, int z) : base(x, y)
        {
            Z = z;
            Console.WriteLine($"Child constructor called → Z = {Z}");
        }
    }

    public class Question3
    {
        public static void Run()
        {
            Console.WriteLine("\nQuestion 3: Constructor Chaining\n");

      
            Child child = new Child(10, 20, 30);

            Console.WriteLine($"\nFinal Values → X = {child.X}, Y = {child.Y}, Z = {child.Z}");
        }
    }
}
