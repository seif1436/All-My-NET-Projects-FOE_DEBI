using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_7
{
    public  class Parent1
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Parent1(int x, int y)
        {
            X = x;
            Y = y;
        }

        
        public virtual int Product()
        {
            return X * Y;
        }
    }

   
    public class ChildNew : Parent1
    {
        public ChildNew(int x, int y) : base(x, y) { }

        
        public new int Product()
        {
            return (X * Y) + 10;  
        }
    }

    
    public class ChildOverride : Parent1
    {
        public ChildOverride(int x, int y) : base(x, y) { }

        
        public  override int Product()
        {
            return (X * Y) + 100;
        }
    }

    public class Question4
    {
        public static void Run()
        {
            Console.WriteLine("Question 4: Demonstrating 'new' vs 'override' in method overriding\n");

            Parent1 p1 = new ChildNew(5, 4);
            Parent1 p2 = new ChildOverride(5, 4);

            Console.WriteLine("🔹 Using 'new' keyword:");
            Console.WriteLine($"Called through Parent reference → Product = {p1.Product()}");
            Console.WriteLine($"Called through Child reference  → Product = {(new ChildNew(5, 4)).Product()}");

            Console.WriteLine("\n🔹 Using 'override' keyword:");
            Console.WriteLine($"Called through Parent reference → Product = {p2.Product()}");
            Console.WriteLine($"Called through Child reference  → Product = {(new ChildOverride(5, 4)).Product()}");

        }
    }
}
/*
  'override' replaces a base class method (runtime binding - polymorphism), while 'new' hides it (compile-time binding).    
 
 
 */
