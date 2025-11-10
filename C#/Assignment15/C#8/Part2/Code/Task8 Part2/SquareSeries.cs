using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task8_Part2
{
    public class SquareSeries : IShapeSeries
    {
        private int side = 1;
        public int CurrentShapeArea { get; set; }

        public void GetNextArea()
        {
            CurrentShapeArea = side * side;
            side++;
        }

        public void ResetSeries()
        {
            side = 1;
        }
    }


}
