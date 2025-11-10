namespace C_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("========= C# OOP Questions =========");
                Console.WriteLine("1. Car Constructors");
                Console.WriteLine("2. Calculator Overloading");
                Console.WriteLine("3. Constructor Chaining");
                Console.WriteLine("4. new vs override");
                Console.WriteLine("5. ToString() Polymorphism");
                Console.WriteLine("6. IShape Interface");
                Console.WriteLine("7. Default Implementation in Interface (C# 8)");
                Console.WriteLine("8. IMovable Interface Reference");
                Console.WriteLine("9. Multiple Interfaces Example");
                Console.WriteLine("10. Abstract Class & Virtual Methods");
                Console.WriteLine("0. Exit");
                Console.WriteLine("====================================");
                Console.Write("Select a question (0-10): ");

                string? choice = Console.ReadLine();

             switch (choice)
                {
                    case "1":
                        Question1.Run();
                        break;
                            case "2":
                               Question2.Run();
                               break;
                         case "3":
                               Question3.Run();
                               break;
                        case "4":
                               Question4.Run();
                               break;
                           case "5":
                               Question5.Run();
                               break;
                           case "6":
                               Question6.Run();
                               break;
                         /*  case "7":
                               Question7.Run();
                               break;
                           case "8":
                               Question8.Run();
                               break;
                           case "9":
                               Question9.Run();
                               break;
                           case "10":
                               Question10.Run();
                               break;
                           case "0":
                               return;
                           default:
                               Console.WriteLine("❌ Invalid choice! Press any key to try again...");
                               Console.ReadKey();
                               break;
                        */
                }

                Console.WriteLine("\n\nPress any key to return to menu...");
                Console.ReadKey();
            }
        }
    }
}
