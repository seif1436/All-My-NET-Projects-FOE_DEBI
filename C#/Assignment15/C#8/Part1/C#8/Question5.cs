using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_8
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
            return $"Parent → (X={X}, Y={Y})";
        }
    }

   
    public class Child2 : Parent2
    {
        public int Z { get; set; }

        public Child2(int x, int y, int z) : base(x, y)
        {
            Z = z;
        }

        
        public override string ToString()
        {
            return $"Child → (X={X}, Y={Y}, Z={Z})";
        }
    }

    public class Question5
    {
        public static void Run()
        {
            Console.WriteLine("\nQuestion 5: Demonstrating ToString() Polymorphism\n");

            Parent2 parent = new Parent2(10, 20);
            Child2 child = new Child2(1, 2, 3);

            Console.WriteLine(parent.ToString());
            Console.WriteLine(child.ToString());

            
            Parent2 poly = new Child2(5, 6, 7);
            Console.WriteLine("\nPolymorphic call → " + poly.ToString());
        }
    }
}
/*
 To display object information in a readable and meaningful way
instead of the default system format.
 */
