using System;

class Program
{
    enum DayOfWeek
    {
        Monday = 1,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday,
        Sunday
    }

    static void Main()
    {
        Console.Write("Enter a number (1-7): ");
        string input = Console.ReadLine();

        try
        {
            int number = int.Parse(input);

          
            DayOfWeek day = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), number.ToString());

       
            Console.WriteLine($"The day is: {day}");
        }
        catch (ArgumentException)
        {
            Console.WriteLine("Invalid number! No matching day found.");
        }
        catch (FormatException)
        {
            Console.WriteLine("Please enter a valid number.");
        }
    }
    // If the user enters a value outside the range 1–7,
    // Enum.Parse will throw an ArgumentException 
    // because there is no matching enum value for that number.

}
