using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_6
{
    public class TypeA
    {
        private int F = 10;
        internal int G = 20;
        public int H = 30;

        public void ShowInsideClass()
        {
            Console.WriteLine("Inside TypeA class:");
            Console.WriteLine($"F = {F}"); //  متاح لأنه داخل نفس الكلاس
            Console.WriteLine($"G = {G}"); //  متاح
            Console.WriteLine($"H = {H}"); //  متاح
        }
    }

    public static class Question2
    {
        public static void Run()
        {
            TypeA obj = new TypeA();
            obj.ShowInsideClass();

            Console.WriteLine("\nAccess from outside TypeA (same project):");
            // Console.WriteLine(obj.F);  غير مسموح (private)
            Console.WriteLine($"G = {obj.G}"); //  internal → متاح داخل نفس المشروع
            Console.WriteLine($"H = {obj.H}"); //  public → متاح في أي مكان
        }
    }
    // Question: How do access modifiers impact the scope and visibility of a class member?  
    // Access modifiers determine where a class member can be accessed.
    // private: only within the same class.
    // internal: within the same project (assembly).
    // public: accessible from anywhere.
}
