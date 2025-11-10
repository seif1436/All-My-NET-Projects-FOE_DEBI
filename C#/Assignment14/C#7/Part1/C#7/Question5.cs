using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_7
{
    public class Parent2
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Parent2(int x, int y)
        {
            X = x;
            Y = y;
        }

        
        public override string ToString()
        {
            return $"Parent → (X: {X}, Y: {Y})";
        }
    }

    public class Child1 : Parent2
    {
        public int Z { get; set; }

        public Child1(int x, int y, int z) : base(x, y)
        {
            Z = z;
        }

        public override string ToString()
        {
            return $"Child → (X: {X}, Y: {Y}, Z: {Z})";
        }
    }

    public class Question5
    {
        public static void Run()
        {
            Console.WriteLine("Question 5: Demonstrating ToString() overriding\n");

            Parent2 p = new Parent2(2, 3);
            Child1 c = new Child1(2, 3, 4);

            Console.WriteLine(p.ToString());
            Console.WriteLine(c.ToString());

           
            Parent2 poly = new Child1(5, 6, 7);
            Console.WriteLine("\nPolymorphism Example:");
            Console.WriteLine(poly.ToString());
        }
    }
}

/*
Question: Why is ToString() often overridden in custom classes?
→ To provide a meaningful string representation of an object instead of the default class name.
*/

