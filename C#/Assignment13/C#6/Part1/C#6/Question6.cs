using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_6
{
    // Struct → Value Type
    public struct Point3
    {
        public int X;
        public int Y;
    }

    // Class → Reference Type
    public class Employee1
    {
        public string Name;
        public int Salary;
    }

    public static class Question6
    {
        // Modify struct
        public static void ModifyStruct(Point3 p)
        {
            p.X = 100;
            p.Y = 200;
        }

        // Modify class
        public static void ModifyClass(Employee1 e)
        {
            e.Name = "Modified";
            e.Salary = 9999;
        }

        public static void Run()
        {
            // Struct Example
            Point3 p1 = new Point3 { X = 10, Y = 20 };
            ModifyStruct(p1);
            Console.WriteLine($"Struct after ModifyStruct: X = {p1.X}, Y = {p1.Y}");
            // Output: Still X = 10, Y = 20 (no change)

            // Class Example
            Employee1 emp = new Employee1 { Name = "Seif", Salary = 5000 };
            ModifyClass(emp);
            Console.WriteLine($"Class after ModifyClass: Name = {emp.Name}, Salary = {emp.Salary}");
            // Output: Name = Modified, Salary = 9999 (changed)
        }
    }
}
