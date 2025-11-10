using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_7
{
    public abstract class Shape
    {
        // Virtual method → has default implementation and can be overridden
        public virtual void Draw()
        {
            Console.WriteLine("Drawing Shape");
        }

        // Abstract method → no implementation, must be implemented by derived class
        public abstract double CalculateArea();
    }

    // Derived class
    public class Rectangle1 : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle1(double width, double height)
        {
            Width = width;
            Height = height;
        }

        // Override virtual method
        public override void Draw()
        {
            Console.WriteLine("Drawing Rectangle");
        }

        // Implement abstract method
        public override double CalculateArea()
        {
            return Width * Height;
        }
    }

    public class Question10
    {
        public static void Run()
        {
            Console.WriteLine("Question 10: Demonstrating abstract and virtual methods\n");

            Shape shape = new Rectangle1(5, 3);
            shape.Draw();
            Console.WriteLine($"Area = {shape.CalculateArea()}");
        }
    }
}

/*
Question: What is the difference between a virtual method and an abstract method in C#?
 A virtual method has a default implementation that can be overridden.
 An abstract method has no implementation and must be overridden in derived classes.
*/

