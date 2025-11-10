using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_6
{
    public struct Point2
    {
        public int X;
        public int Y;

        public Point2(int x, int y)
        {
            X = x;
            Y = y;
        }

        // Overriding ToString() to display custom format
        public override string ToString()
        {
            return $"Point → X: {X}, Y: {Y}";
        }
    }

    public static class Question5
    {
        public static void Run()
        {
            Point p1 = new Point(5, 10);
            Point p2 = new Point(15, 25);
            Point p3 = new Point(0, 0);

            Console.WriteLine(p1.ToString());
            Console.WriteLine(p2.ToString());
            Console.WriteLine(p3.ToString());
        }
    }
   // Question: How does overriding methods like ToString() improve code readability?
    // by providing a meaningful text representation of objects.
}
