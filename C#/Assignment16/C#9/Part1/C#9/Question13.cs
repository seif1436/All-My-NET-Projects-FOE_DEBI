using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_9
{
    internal class Question13
    {
        public static void Run()
        {
            Rectangle r1 = new Rectangle(4, 6);
            Rectangle r2 = new Rectangle(10, 12);

            Console.WriteLine($"قبل التبديل: r1 = {r1}, r2 = {r2}");
            Swap(ref r1, ref r2);
            Console.WriteLine($"بعد التبديل: r1 = {r1}, r2 = {r2}");
        }

        public static void Swap(ref Rectangle a, ref Rectangle b)
        {
            Rectangle temp = a;
            a = b;
            b = temp;
        }
    }

    public struct Rectangle
    {
        public double Length { get; set; }
        public double Width { get; set; }

        public Rectangle(double length, double width)
        {
            Length = length;
            Width = width;
        }

        public override string ToString() => $"Length={Length}, Width={Width}";
    }
}
