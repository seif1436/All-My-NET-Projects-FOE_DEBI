namespace C_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; 

            Console.WriteLine("=== C#9 Practice Project ===");
            Console.WriteLine("اختر رقم السؤال للتشغيل (1 إلى 15):");
            Console.Write(" رقم السؤال: ");
            string? input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    Question1.Run();  // Enum Weekdays
                    break;
                case "2":
                    Question2.Run();  // Enum Grades with short
                    break;
                case "3":
                    Question3.Run();  // Person with Department
                    break;
                case "4":
                    Question4.Run();  // Child with sealed Salary
                    break;
              /*  case "5":
                    Question5.Run();  // Static method (Perimeter)
                    break;*/
                case "6":
                    Question6.Run();  // Operator Overloading
                    break;
                case "7":
                    Question7.Run();  // Enum Gender with byte
                    break;
                case "8":
                    Question8.Run();  // Temperature Conversion
                    break;
                case "9":
                    Question9.Run();  // Enum.TryParse
                    break;
              /*  case "10":
                    Question10.Run(); // Employee.Equals + SearchArray
                    break;*/
                case "11":
                    Question11.Run(); // Generic Max Method
                    break;
                case "12":
                    Question12.Run(); // ReplaceArray
                    break;
                case "13":
                    Question13.Run(); // Swap Rectangle
                    break;
              /*  case "14":
                    Question14.Run(); // Department Search
                    break;
                case "15":
                    Question15.Run(); // Circle struct vs class
                    break;*/
                default:
                    Console.WriteLine(" رقم غير صحيح! حاول تاني.");
                    break;
            }

            Console.WriteLine("\nاضغط أي مفتاح للخروج...");
            Console.ReadKey();
        }
    }
}
