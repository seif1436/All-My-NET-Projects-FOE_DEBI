using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Task10
{

    public class CloneEmployeeArray
    {
        public string Name { get; set; }
        public decimal Salary { get; set; }

        public static void Demo()
        {
            CloneEmployeeArray[] original = {
            new CloneEmployeeArray { Name="Ali", Salary=5000 },
            new CloneEmployeeArray { Name="Sara", Salary=4000 }
        };

            // Clone array
            CloneEmployeeArray[] cloned = (CloneEmployeeArray[])original.Clone();

            Console.WriteLine("Original array:");
            foreach (var e in original)
                Console.WriteLine($"{e.Name}: {e.Salary}");

            Console.WriteLine("Cloned array:");
            foreach (var e in cloned)
                Console.WriteLine($"{e.Name}: {e.Salary}");
        }
    }

    /*
    Question: How do constraints in generic programming ensure type safety and improve reliability?
    Answer: Constraints restrict the types that can be used with generics, ensuring methods work correctly and safely with expected types.
    */

}
