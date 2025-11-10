using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace C_8
{
    public class Car
    {
        // خصائص (Properties)
        public int Id { get; set; }
        public string Brand { get; set; }
        public double Price { get; set; }

        // 1️⃣ Default constructor (بدون أي بارامترات)
        public Car()
        {
            Id = 0;
            Brand = "Unknown";
            Price = 0.0;
        }

        // 2️⃣ Constructor برقم Id فقط
        public Car(int id)
        {
            Id = id;
            Brand = "Unknown";
            Price = 0.0;
        }

        // 3️⃣ Constructor برقم Id واسم Brand
        public Car(int id, string brand)
        {
            Id = id;
            Brand = brand;
            Price = 0.0;
        }

        // 4️⃣ Constructor بكل الخصائص
        public Car(int id, string brand, double price)
        {
            Id = id;
            Brand = brand;
            Price = price;
        }

        // Method لعرض تفاصيل العربية
        public void ShowInfo()
        {
            Console.WriteLine($"Car Info → Id: {Id}, Brand: {Brand}, Price: {Price}");
        }
    }

    public class Question1
    {
        public static void Run()
        {
            Console.WriteLine("Question 1: Demonstrating Multiple Constructors\n");

        
            Car car1 = new Car();
            Car car2 = new Car(101);
            Car car3 = new Car(102, "Toyota");
            Car car4 = new Car(103, "BMW", 750000);

           
            car1.ShowInfo();
            car2.ShowInfo();
            car3.ShowInfo();
            car4.ShowInfo();
        }
    }
}
//  Answer:
// When you define any custom constructor in C#, 
// the compiler stops generating the default constructor automatically.
// That’s why you need to write it manually if you still want it.


