using System;
using System.Text;

class Program
{
    static void Main()
    {  // Q1();
       // Q2();
       // Q3();
      //  Q4();
      //  Q5();
      //  Q6();
      //  Q7();
       // Q8();

    }
    //=================================================
    static void Q1()
    {

        Console.Write("Enter a string: ");
        string input = Console.ReadLine();

        try
        {
            int parsed = int.Parse(input);
            Console.WriteLine($"int.Parse: {parsed}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"int.Parse error: {ex.Message}");
        }

        try
        {
            int converted = Convert.ToInt32(input);
            Console.WriteLine($"Convert.ToInt32: {converted}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Convert.ToInt32 error: {ex.Message}");
        }

        // Difference between int.Parse and Convert.ToInt32 when handling null:
        // int.Parse(null) → throws ArgumentNullException
        // Convert.ToInt32(null) → returns 0
    }
    //=================================================

    static void Q2()
    {

        Console.Write("Enter a number: ");
        string input = Console.ReadLine();

        int number;
        bool isValid = int.TryParse(input, out number);

        if (isValid)
        {
            Console.WriteLine($"You entered: {number}");
        }
        else
        {
            Console.WriteLine("Error: Invalid number.");
        }

        // Question: Why is TryParse recommended over Parse in user-facing applications?
        // Answer: TryParse does not throw exceptions on invalid input; it safely returns false,
        // making it more efficient and user-friendly for handling unpredictable user input.
    }
    //=================================================
    static void Q3()
    {

        object obj;

        obj = 10;
        Console.WriteLine($"Value: {obj}, HashCode: {obj.GetHashCode()}");

        obj = "Seif";
        Console.WriteLine($"Value: {obj}, HashCode: {obj.GetHashCode()}");

        obj = 12.5;
        Console.WriteLine($"Value: {obj}, HashCode: {obj.GetHashCode()}");

        // Question: Explain the real purpose of the GetHashCode() method.
        // Answer: GetHashCode() returns a numeric value (hash code) that represents
        // the object's data for use in hashing algorithms and data structures like
        // dictionaries or hash tables. It helps quickly locate objects but is NOT guaranteed to be unique.
    }
    //=================================================
    class Person
    {
        public string Name { get; set; }
    }
    static void Q4()
    {
   
    Person p1 = new Person();
    p1.Name = "Seif";

        Person p2 = p1; // p2 يشاور على نفس الكائن بتاع p1

    p2.Name = "Mr Z"; // تعديل الاسم من خلال p2

        Console.WriteLine($"p1.Name = {p1.Name}"); // الناتج: Mr Z
        Console.WriteLine($"p2.Name = {p2.Name}"); // الناتج: Mr Z

        // Question: What is the significance of reference equality in .NET?
        // Answer: Reference equality means that two variables refer to the same memory location.
        // Changing the object through one reference affects the other, which is important for
        // understanding object sharing and behavior of reference types in .NET.
    }

    //=================================================
    static void Q5()
    {

        string message = "Hello ";
        Console.WriteLine("Before modification: " + message);
        Console.WriteLine("HashCode before: " + message.GetHashCode());

        // تعديل النص (لكن فعلياً بيتعمل كائن جديد)
        message += "Hi Willy";
        Console.WriteLine("\nAfter modification: " + message);
        Console.WriteLine("HashCode after: " + message.GetHashCode());

        // Strings are immutable in C#.
        // This means every time you modify a string, 
        // a new string object is created in memory.
        // The old one remains unchanged, 
        // which is why the GetHashCode() changes after modification.

    }
    //=================================================
    static void Q6()
    {

        StringBuilder sb = new StringBuilder("Hi Willy");
        Console.WriteLine("Before modification: " + sb.ToString());
        Console.WriteLine("HashCode before: " + sb.GetHashCode());

        // Append text 
        sb.Append(" - Welcome!");
        Console.WriteLine("\nAfter modification: " + sb.ToString());
        Console.WriteLine("HashCode after: " + sb.GetHashCode());
        // StringBuilder is mutable, unlike string.
        // It modifies the existing object instead of creating a new one each time.
        // This improves performance when doing many string operations (like appending in loops),
        // avoiding memory overhead caused by multiple string copies.

    }
    //=================================================
    /*Q 
     * // StringBuilder is faster for large-scale string modifications 
        // because it is mutable and uses a dynamic buffer in memory.
        // It modifies the existing data without creating new string objects every time,
        // avoiding the overhead of memory allocation and garbage collection
        // that happens with normal string concatenation.

     */
    static void Q7() {

        Console.Write("Enter first number: ");
        int num1 = int.Parse(Console.ReadLine());

        Console.Write("Enter second number: ");
        int num2 = int.Parse(Console.ReadLine());

        int sum = num1 + num2;

        // 1️⃣ باستخدام الـ concatenation
        Console.WriteLine("Sum is " + num1 + " + " + num2 + " = " + sum);

        // 2️⃣ باستخدام string.Format
        Console.WriteLine(string.Format("Sum is {0} + {1} = {2}", num1, num2, sum));

        // 3️⃣ باستخدام string interpolation
        Console.WriteLine($"Sum is {num1} + {num2} = {sum}");

        // String interpolation ($"...") is the most used method 
        // because it is more readable, concise, and reduces errors.
        // It allows embedding variables directly inside the string 
        // without using indexes like string.Format or multiple + operators.


    }
    //=================================================
    static void Q8()
    {

       
        StringBuilder sb = new StringBuilder("Hello");

        // 1️ Append text
        sb.Append(" World");
        Console.WriteLine("After Append: " + sb.ToString());

        // 2️ Replace substring
        sb.Replace("World", "C#");
        Console.WriteLine("After Replace: " + sb.ToString());

        // 3️ Insert string at specific position
        sb.Insert(0, "Hi, ");
        Console.WriteLine("After Insert: " + sb.ToString());

        // 4️ Remove portion of text
        sb.Remove(0, 4);
        Console.WriteLine("After Remove: " + sb.ToString());

    }
    // StringBuilder is designed for efficient and frequent text modifications.
    // Unlike string (which is immutable), StringBuilder is mutable,
    // meaning it changes the existing buffer in memory instead of creating new objects.
    // This reduces memory allocation and improves performance 
    // when performing many operations like append, replace, insert, and remove.


}

