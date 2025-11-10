using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_7
{
    public class Parent
    {
        public int X { get; set; }
        public int Y { get; set; }

        // Constructor to initialize X and Y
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

        // Constructor chaining using base(...)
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
            Console.WriteLine("Question 3: Demonstrating Constructor Chaining in Inheritance\n");

            // Create an instance of Child 
            Child obj = new Child(10, 20, 30);

            Console.WriteLine($"\nFinal Values → X: {obj.X}, Y: {obj.Y}, Z: {obj.Z}");

        }
    }
}
/*What is the purpose of constructor chaining in inheritance?
 
Constructor chaining ensures that when a derived class object is created, 
the base class constructor is called first to initialize inherited members.
 
 
 
 
 
 */