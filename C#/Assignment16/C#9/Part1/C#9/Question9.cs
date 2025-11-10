using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_9
{
    internal class Question9
    {
        public static void Run()
        {
            Console.Write("اكتب قيمة من درجات التقييم (A, B, C, D, F): ");
            string? input = Console.ReadLine();

            if (Enum.TryParse(input, true, out Grades1 grade))
            {
                Console.WriteLine($"تم التحويل بنجاح: {grade}");
            }
            else
            {
                Console.WriteLine(" إدخال غير صالح! لا توجد قيمة بهذا الاسم.");
            }
        }
    }

    enum Grades1
    {
        A = 5,
        B = 4,
        C = 3,
        D = 2,
        F = 1
    }
}

