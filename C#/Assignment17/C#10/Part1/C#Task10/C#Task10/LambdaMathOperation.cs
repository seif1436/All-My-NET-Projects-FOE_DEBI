using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Task10
{

    public class LambdaMathOperation
    {
        public static void Run()
        {
            Func<double, double, double> divide = (x, y) => x / y;

            Console.WriteLine("10 / 2 = " + divide(10, 2));
        }
    }

    // Q: What does this class demonstrate?
    // A: It demonstrates using a lambda expression with Func<double,double,double> for math operations.

}
