using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_9
{
    public class Person
    {
        public string Name { get; set; }
        public virtual string Department { get; set; } 

        public Person(string name, string department)
        {
            Name = name;
            Department = department;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Name: {Name}, Department: {Department}");
        }
    }

    public class Question3
    {
        public static void Run()
        {
            Console.WriteLine("\nQuestion 3: Person with Department\n");

            Person p1 = new Person("Ahmed", "IT");
            Person p2 = new Person("Sara", "HR");

            p1.ShowInfo();
            p2.ShowInfo();

        }
    }
}