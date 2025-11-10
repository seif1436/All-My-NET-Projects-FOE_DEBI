using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_9
{
    public class Parent
    {
        public virtual double Salary { get; set; } = 5000;
    }

    public class Child : Parent
    {

        public sealed override double Salary
        {
            get => base.Salary;
            set => base.Salary = value;
        }

        public void DisplaySalary()
        {
            Console.WriteLine($"Child Salary: {Salary}");
        }
    }

    public class Question4
    {
        public static void Run()
        {
            Console.WriteLine("\nQuestion 4: Sealed Salary Property\n");

            Child c = new Child();
            c.Salary = 8000;
            c.DisplaySalary();
        }
    }
}