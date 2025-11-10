using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_6
{
    public struct Employee
    {
        private int EmpId;
        private string Name;
        private double Salary;

        // Constructor
        public Employee(int empId, string name, double salary)
        {
            EmpId = empId;
            Name = name;
            Salary = salary;
        }

        // Getter and Setter methods
        public string GetName()
        {
            return Name;
        }

        public void SetName(string newName)
        {
            if (!string.IsNullOrWhiteSpace(newName))
                Name = newName;
            else
                Console.WriteLine("Invalid name!");
        }

        // Property for Salary (Encapsulated Access)
        public double EmployeeSalary
        {
            get { return Salary; }
            set
            {
                if (value >= 0)
                    Salary = value;
                else
                    Console.WriteLine("Salary cannot be negative!");
            }
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"ID: {EmpId}, Name: {Name}, Salary: {Salary}");
        }
    }

    public static class Question3
    {
        public static void Run()
        {
            Employee emp = new Employee(1, "Willy", 5000);
            emp.DisplayInfo();

            // Using method to update name
            emp.SetName("Seif");
            Console.WriteLine($"Updated Name: {emp.GetName()}");

            // Using property to update salary
            emp.EmployeeSalary = 6500;
            emp.DisplayInfo();

            // Trying invalid inputs
            emp.SetName("");
            emp.EmployeeSalary = -1000;
        }
    }
}
