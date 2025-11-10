using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_8
{
    public interface IShape
    {
        double Area { get; }   
        void Draw();           
    }

    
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
            Console.WriteLine($"Drawing Rectangle with width={Width} and height={Height}");
        }
    }

  
    public class Question6
    {
        public static void Run()
        {
            Console.WriteLine("\nQuestion 6: Implementing IShape Interface\n");

            Rectangle rect = new Rectangle(10, 5);
            rect.Draw();
            Console.WriteLine($"Area = {rect.Area}");
        }
    }
}

/*Because an interface only defines a contract (methods & properties)
without implementation — you must create a class that implements it.

 */