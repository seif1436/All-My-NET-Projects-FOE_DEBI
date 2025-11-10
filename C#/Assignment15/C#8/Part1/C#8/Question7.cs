using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_8
{
    public interface IShape1
    {
        double Area { get; }
        void Draw1();
        void PrintDetails(); 
    }

    public class Circle : IShape1
    {
        public double Radius { get; set; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        public double Area => Math.PI * Radius * Radius;

        public void Draw1()
        {
            Console.WriteLine($"Drawing Circle with radius = {Radius}");
        }

        public void PrintDetails() 
        {
            Console.WriteLine("This is a shape with default details.");
        }
    }

    public class Question7
    {
        public static void Run()
        {
            Console.WriteLine("\nQuestion 7: Default Implementation in Interface\n");

            Circle circle = new Circle(5);
            circle.Draw1();
            Console.WriteLine($"Area = {circle.Area}");
            circle.PrintDetails(); 
        }
    }
}

/*Default implementations in interfaces allow adding new methods without
 * breaking existing classes that already implement the interface.
 */