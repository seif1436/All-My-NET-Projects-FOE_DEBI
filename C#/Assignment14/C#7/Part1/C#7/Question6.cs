using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_7
{
    // Define interface
    public interface IShape
    {
        double Area { get; }  
        void Draw();           
    }

    // Implement interface in Rectangle
    public class Rectangle : IShape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public double Area => Width * Height;

        public void Draw()
        {
            Console.WriteLine($"Drawing a rectangle with width = {Width}, height = {Height}, area = {Area}");
        }
    }

    public class Question6
    {
        public static void Run()
        {
            Console.WriteLine("Question 6: Implementing Interface IShape\n");

            IShape rect = new Rectangle(5, 10);
            rect.Draw();
            Console.WriteLine($"Area: {rect.Area}");
        }
    }
}

/*
Question: Why can't you create an instance of an interface directly?
 Because an interface only defines a contract (methods/properties) without implementation,
  so it cannot be instantiated — only classes that implement it can be created.
*/

