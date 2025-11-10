using System;
namespace C_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Choose a question (1–6):");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                     case 1:
                    Question1.Run();
                    break;
                   case 2:
                      Question2.Run();
                      break;
                 case 3:
                      Question3.Run();
                      break;
                 case 4:
                     Question4.Run();
                     break;
                 case 5:
                     Question5.Run();
                     break;
                 case 6:
                     Question6.Run();
                     break; 
                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
    }
}
