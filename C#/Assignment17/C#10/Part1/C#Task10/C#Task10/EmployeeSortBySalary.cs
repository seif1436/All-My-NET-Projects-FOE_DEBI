using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Task10
{


    public class EmployeeSortBySalary
    {
        public string Name { get; set; }
        public decimal Salary { get; set; }

        public static void DisplaySorted()
        {
            EmployeeSortBySalary[] employees = {
            new EmployeeSortBySalary { Name="Ali", Salary=5000 },
            new EmployeeSortBySalary { Name="Sara", Salary=4000 },
            new EmployeeSortBySalary { Name="Omar", Salary=6000 }
        };

            Array.Sort(employees, (e1, e2) => e1.Salary.CompareTo(e2.Salary));

            Console.WriteLine("Employees sorted by salary:");
            foreach (var e in employees)
                Console.WriteLine($"{e.Name}: {e.Salary}");
        }
    }

    /*
    Question: What are the benefits of using a generic sorting algorithm over a non-generic one?
    Answer: Generics allow the same sorting code to work with any type, provide type safety, and reduce code duplication.
    */

}
