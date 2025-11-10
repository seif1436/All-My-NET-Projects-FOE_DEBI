using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_7
{
    public class Car
    {
        public int Id { get; set; }
        public string Brand { get; set; }
        public double Price { get; set; }

        // 1️ Default constructor
        public Car()
        {
            Id = 0;
            Brand = "Unknown";
            Price = 0.0;
        }

        // 2️ Constructor with one parameter (Id)
        public Car(int id)
        {
            Id = id;
            Brand = "Unknown";
            Price = 0.0;
        }

        // 3️ Constructor with two parameters (Id, Brand)
        public Car(int id, string brand)
        {
            Id = id;
            Brand = brand;
            Price = 0.0;
        }

        // 4️ Constructor with all three parameters
        public Car(int id, string brand, double price)
        {
            Id = id;
            Brand = brand;
            Price = price;
        }

        public override string ToString()
        {
            return $"Car [Id = {Id}, Brand = {Brand}, Price = {Price}]";
        }
    }
    public class Question1
    {
        public static void Run()
        {
            Console.WriteLine("Question 1: Demonstrating Constructor Overloading\n");

            
            Car car1 = new Car();
            Car car2 = new Car(101);
            Car car3 = new Car(102, "Toyota");
            Car car4 = new Car(103, "BMW", 250000.50);
            Console.WriteLine(" Cars Created:");
            Console.WriteLine(car1);
            Console.WriteLine(car2);
            Console.WriteLine(car3);
            Console.WriteLine(car4);
        }
        // Question: Why does defining a custom constructor suppress the default constructor in C#?
        // "the compiler no longer provides the default (parameterless) constructor automatically
           //"This is because C# assumes you want full control over how objects of the class are initialized
                          
    }
}
