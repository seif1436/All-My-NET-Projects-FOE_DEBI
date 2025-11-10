using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task8_Part2
{
    public class Shape : IComparable<Shape>
    {
        public string Name { get; set; }
        public double Area { get; set; }

        public int CompareTo(Shape other)
        {
            return Area.CompareTo(other.Area);
        }
    }


}
