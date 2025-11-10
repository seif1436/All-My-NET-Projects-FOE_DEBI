using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_9
{
    internal class Question6
    {

        public static void Run()
        {
            ComplexNumber c1 = new ComplexNumber(3, 4);
            ComplexNumber c2 = new ComplexNumber(2, 5);

            ComplexNumber result = c1 * c2; // Using overloaded *

            Console.WriteLine($"({c1}) * ({c2}) = {result}");
        }
    }

    public class ComplexNumber
    {
        public double Real { get; }
        public double Imaginary { get; }

        public ComplexNumber(double real, double imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }

        public static ComplexNumber operator *(ComplexNumber a, ComplexNumber b)
        {
            // (a + bi)(c + di) = (ac - bd) + (ad + bc)i
            double real = (a.Real * b.Real) - (a.Imaginary * b.Imaginary);
            double imag = (a.Real * b.Imaginary) + (a.Imaginary * b.Real);
            return new ComplexNumber(real, imag);
        }

        public override string ToString() => $"{Real} + {Imaginary}i";
    }
}

