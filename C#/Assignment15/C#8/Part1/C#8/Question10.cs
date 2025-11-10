using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_8
{
    public abstract class Shape
    {

        public virtual void Draw3()
        {
            Console.WriteLine("Drawing Shape");
        }

 
        public abstract double CalculateArea();
    }

    public class Rectangle2 : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle2(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public override void Draw3()
        {
            Console.WriteLine("Drawing Rectangle");
        }

        public override double CalculateArea()
        {
            return Width * Height;
        }
    }

    public class Question10
    {
        public static void Run()
        {
            Console.WriteLine("\nQuestion 10: Abstract Class and Methods\n");

            Shape rect = new Rectangle2(5, 10);
            rect.Draw3();
            Console.WriteLine($"Area = {rect.CalculateArea()}");
        }
    }
}
