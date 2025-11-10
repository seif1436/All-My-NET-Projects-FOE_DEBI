using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_7
{
    
    public interface IShape1
    {
        double Area { get; }
        void Draw();

       
        void PrintDetails()
        {
            Console.WriteLine("This is a shape with an area property and a draw method.");
        }
    }

    
    public class Circle : IShape1
    {
        public double Radius { get; set; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        public double Area => Math.PI * Radius * Radius;

        public void Draw()
        {
            Console.WriteLine($"Drawing a circle with radius = {Radius}, area = {Area:F2}");
        }
    }

    public class Question7
    {
        public static void Run()
        {
            Console.WriteLine("Question 7: Default Implementation in Interface\n");

            IShape1 circle = new Circle(5);
            circle.Draw();
            circle.PrintDetails(); 
        }
    }
}

/*
Question: What are the benefits of default implementations in interfaces introduced in C# 8.0?
 They allow adding new methods to interfaces without breaking existing classes,
  improving backward compatibility and code flexibility.
*/

