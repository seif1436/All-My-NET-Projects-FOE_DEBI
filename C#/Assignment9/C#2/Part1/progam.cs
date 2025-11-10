using System;

class PracticeQuestions
{
    static void Main(string[] args)
    {
        // ------------------ Problem 1 ------------------

        // This program calculates the sum of two integers and prints it.
        int x = 10;  // Declare and initialize variable x with value 10
        int y = 20;  // Declare and initialize variable y with value 20

        /* Calculate the sum of x and y,
           and store it in the variable sum */

        int sum = x + y;
        /* Question: What is the shortcut to comment and uncomment in Visual Studio?
        Ctrl + K, Ctrl + C to comment
        Ctrl + K, Ctrl + U to uncomment a selected block.*/
        Console.WriteLine(sum);  // Output the result (should print 30)

        // ------------------ Problem 2 ------------------
        int x = 10;                 // Corrected: use int, not string
        int y = 5;                  // Added declaration for 'y'
        Console.WriteLine(x + y);   // Outputs: 15
        /*❓ Question: Difference between runtime error and logical error
        Answer:

        Runtime Error: Occurs while the program is running (e.g., division by zero).
        Logical Error: Program runs but gives incorrect results.*/



        // ------------------ Problem 3 ------------------
        string FullName = "John Doe";
        int Age = 25;
        double MonthlySalary = 5000.00;
        bool IsStudent = true;
        /*❓ Question: Why follow naming conventions like PascalCase in C#?
        Answer:
        PascalCase improves readability, maintains consistency, and follows C# standards
        , making code easier to understand and maintain.*/

        // ------------------ Problem 4 ------------------
        // توضيح تأثير تعديل كائن مرجعي على كل المتغيرات المرتبطة به
        Person person1 = new Person();
        person1.Name = "Alice";
        Person person2 = person1;
        person2.Name = "Bob";
        Console.WriteLine(person1.Name); // Bob
        /*❓ Question: Difference between value types and reference types
        Answer:

        Value Types store data directly (e.g., int, double). Each variable holds its own copy.

        Reference Types store references to memory locations (e.g., class, string, arrays).

        */
        // ------------------ Problem 5 ------------------
        int x = 15;
        int y = 4;

        Console.WriteLine("Sum: " + (x + y));
        Console.WriteLine("Difference: " + (x - y));
        Console.WriteLine("Product: " + (x * y));
        Console.WriteLine("Division: " + (x / y));      // Integer division: 3
        Console.WriteLine("Remainder: " + (x % y));
        /*❓ Question: Output of int a = 2, b = 7; Console.WriteLine(a % b);
        Answer:
        2 % 7 results in 2 (since 2 is less than 7 and cannot be divided).
        Output: 2*/

        // ------------------ Problem 6 ------------------
        // التحقق من كون الرقم أكبر من 10 و زوجي
        int number = 12;
        if (number > 10 && number % 2 == 0)
        {
            Console.WriteLine("The number is greater than 10 and even.");
        }
        /*❓ Question: Difference between && and &
Answer:

&& is logical AND: evaluates second condition only if first is true (short-circuit).

& is bitwise AND (if used with integers) or logical AND (evaluates both sides regardless).

*/

        // ------------------ Problem 7 ------------------
        // تحويل double إلى int باستخدام التحويل الصريح
        double myDouble = 9.8;
        int myInt = (int)myDouble;
        Console.WriteLine("Original: " + myDouble);
        Console.WriteLine("Casted: " + myInt);
        /*❓ Question: Why is explicit casting required for double to int?
Answer:
Because converting from a floating-point type to an integer may lead to data loss,
 so it must be done explicitly to acknowledge the risk.*/

        // ------------------ Problem 8 ------------------
        // تحويل عمر المستخدم من نص إلى رقم وفحصه
        Console.Write("ادخل عمرك: ");
        string ageInput = Console.ReadLine();
        try
        {
            int parsedAge = int.Parse(ageInput);
            if (parsedAge > 0)
            {
                Console.WriteLine("Valid age: " + parsedAge);
            }
            else
            {
                Console.WriteLine("Age must be greater than 0.");
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid input. Please enter a valid number.");
        }
        /*❓ Question: What exception might occur if input is invalid?
Answer:
FormatException if the input is non-numeric. Handle it using try-catch.*/

        // ------------------ Problem 9 ------------------
        // الفرق بين ++x و x++
        int x3 = 5;
        int result = ++x3 + x3++; // 6 + 6 = 12
        Console.WriteLine("x = " + x3); // 7
        Console.WriteLine("result = " + result); // 12
    }
}

class Person
{
    public string Name;
}
