using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Task10
{

    public class ManagerSort : IComparable<ManagerSort>
    {
        public string Name { get; set; }
        public decimal Salary { get; set; }

        public int CompareTo(ManagerSort? other)
        {
            if (other == null) return 1;
            return this.Salary.CompareTo(other.Salary);
        }

        public static void DisplaySorted()
        {
            ManagerSort[] managers = {
            new ManagerSort { Name="Alice", Salary=7000 },
            new ManagerSort { Name="Bob", Salary=6500 }
        };

            Array.Sort(managers);

            Console.WriteLine("Managers sorted by salary:");
            foreach (var m in managers)
                Console.WriteLine($"{m.Name}: {m.Salary}");
        }
    }

    /*
    Question: How does implementing IComparable<T> in derived classes enable custom sorting?
    Answer: It allows objects of the class to define their own comparison logic, enabling sorting with standard methods like Array.Sort.
    */

}
