namespace C_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Choose a question (1–10):");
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
               case 7:
                      Question7.Run();
                      break;
                case 8:
                      Question8.Run();
                      break;
                case 9:
                   Question9.Run();
                   break;
                 case 10:
                     Question10.Run();
                     break;
                default:
                    Console.WriteLine("Invalid choice!");
                    break;

            }
        }
    }
}
