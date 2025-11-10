using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Task10
{

    public class EmployeeNameLengthFunc
    {
        public string Name { get; set; }

        public static void CompareByNameLength()
        {
            EmployeeNameLengthFunc[] employees = {
            new EmployeeNameLengthFunc { Name="Ali" },
            new EmployeeNameLengthFunc { Name="Sara" },
            new EmployeeNameLengthFunc { Name="Omar" }
        };

            // Use Func delegate to compare name length
            Func<EmployeeNameLengthFunc, EmployeeNameLengthFunc, bool> compare =
                (e1, e2) => e1.Name.Length > e2.Name.Length;

            Console.WriteLine("Comparisons of name lengths:");
            Console.WriteLine(compare(employees[0], employees[1])); // true or false
            Console.WriteLine(compare(employees[1], employees[2]));
        }
    }

    /*
    Question: What is the advantage of using built-in delegates like Func<T, T, TResult> in generic programming?
    Answer: They simplify passing logic around, allow code reuse, and increase flexibility without writing separate classes for each operation.
    */

}
