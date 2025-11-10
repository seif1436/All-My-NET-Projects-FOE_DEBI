using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Task10
{

    public class MultiCriteriaSortEmployee
    {
        public string Name { get; set; }
        public decimal Salary { get; set; }

        public static void SortBySalaryThenName()
        {
            MultiCriteriaSortEmployee[] employees = {
            new MultiCriteriaSortEmployee { Name="Ali", Salary=5000 },
            new MultiCriteriaSortEmployee { Name="Sara", Salary=5000 },
            new MultiCriteriaSortEmployee { Name="Omar", Salary=6000 }
        };

            Array.Sort(employees, (e1, e2) =>
            {
                int result = e1.Salary.CompareTo(e2.Salary);
                return result != 0 ? result : e1.Name.CompareTo(e2.Name);
            });

            Console.WriteLine("Employees sorted by salary then name:");
            foreach (var e in employees)
                Console.WriteLine($"{e.Name}: {e.Salary}");
        }
    }

    /*
    Question: What are the challenges and benefits of implementing multi-criteria sorting logic in generic methods?
    Answer: Challenges include defining consistent comparison rules; benefits are flexible, reusable sorting without duplicating code.
    */

}
