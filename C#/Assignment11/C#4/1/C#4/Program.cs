namespace C_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Q1();
            //Q2();
            //Q3();
            //Q4();
            //Q5();
            //Q6();
            //Q7();
            Q8();
           // Q9();
            // Q10();

        }
        static void Q1()
        {

            int[] arr1 = new int[3];
            arr1[0] = 10;
            arr1[1] = 20;
            arr1[2] = 30;


            int[] arr2 = new int[] { 40, 50, 60 };


            int[] arr3 = { 70, 80, 90 };


            Console.WriteLine("Array 1: " + string.Join(", ", arr1));
            Console.WriteLine("Array 2: " + string.Join(", ", arr2));
            Console.WriteLine("Array 3: " + string.Join(", ", arr3));

            try
            {
                Console.WriteLine(arr1[5]);
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("Error: Index out of range!");
            }
            // Default values of array elements in C# depend on the type:
            // For int → 0
            // For bool → false
            // For reference types (like string, object) → null
            //
            // When you create a new array with 'new', 
            // all elements are automatically initialized to their default values.


        }
        //========================================================================
        static void Q2()
        {

            int[] arr1 = { 1, 2, 3 };


            int[] arr2 = arr1;
            arr2[0] = 99;

            Console.WriteLine("After shallow copy modification:");
            Console.WriteLine("arr1: " + string.Join(", ", arr1)); // 99, 2, 3
            Console.WriteLine("arr2: " + string.Join(", ", arr2)); // 99, 2, 3

            int[] arr3 = (int[])arr1.Clone();
            arr3[1] = 77;

            Console.WriteLine("\nAfter deep copy modification (Clone):");
            Console.WriteLine("arr1: " + string.Join(", ", arr1)); // 99, 2, 3
            Console.WriteLine("arr3: " + string.Join(", ", arr3)); // 99, 77, 3

            // Difference between Array.Clone() and Array.Copy():
            // Clone() → creates a shallow copy of the entire array as a new array object.
            // Array.Copy() → copies elements from one array to another existing array 
        }
        //========================================================================
        static void Q3()
        {


            int[,] grades = new int[3, 3];


            for (int i = 0; i < grades.GetLength(0); i++)
            {
                Console.WriteLine($"Enter grades for Student {i + 1}:");
                for (int j = 0; j < grades.GetLength(1); j++)
                {
                    Console.Write($"Subject {j + 1}: ");
                    grades[i, j] = int.Parse(Console.ReadLine());
                }
            }

            Console.WriteLine("\n📋 Student Grades:");

            //  طباعة النتائج
            for (int i = 0; i < grades.GetLength(0); i++)
            {
                Console.Write($"Student {i + 1}: ");
                for (int j = 0; j < grades.GetLength(1); j++)
                {
                    Console.Write(grades[i, j] + " ");
                }
                Console.WriteLine();
            }

            // 🔹 عرض الفرق بين GetLength و Length
            Console.WriteLine($"\nTotal elements (Length): {grades.Length}");
            Console.WriteLine($"Rows (GetLength(0)): {grades.GetLength(0)}");
            Console.WriteLine($"Columns (GetLength(1)): {grades.GetLength(1)}");


            // Difference between GetLength() and Length for multi-dimensional arrays:
            //
            // Length → returns the total number of elements in the entire array.
            // Example: 3x3 array → Length = 9
            //
            // GetLength(dimension) → returns the size of a specific dimension.
            // Example: GetLength(0) = number of rows (3)
            //           GetLength(1) = number of columns (3)

        }
        //========================================================================
        static void Q4()
        {

            int[] numbers = { 5, 2, 8, 1, 9 };
            Console.WriteLine("Original array: " + string.Join(", ", numbers));

            //  Sort
            Array.Sort(numbers);
            Console.WriteLine("After Sort: " + string.Join(", ", numbers));

            //  Reverse
            Array.Reverse(numbers);
            Console.WriteLine("After Reverse: " + string.Join(", ", numbers));

            //  IndexOf
            int index = Array.IndexOf(numbers, 8);
            Console.WriteLine("Index of 8: " + index);

            //  Copy
            int[] copyArray = new int[numbers.Length];
            Array.Copy(numbers, copyArray, numbers.Length);
            Console.WriteLine("Copied array: " + string.Join(", ", copyArray));

            //  Clear
            Array.Clear(numbers, 0, 2);
            Console.WriteLine("After Clear (first 2 elements): " + string.Join(", ", numbers));


            // 🔹 Difference between Array.Copy() and Array.ConstrainedCopy():
            // Array.Copy():
            // - Copies elements from one array to another.
            // - If an error occurs during copying, some elements might already be copied before the exception.
            // - Less safe but faster in normal use.

            // Array.ConstrainedCopy():
            // - Guarantees that all elements are copied successfully or none are copied at all.
            // - Provides stronger exception safety (transaction-like behavior).
            // - Commonly used in critical or system-level code for reliability.

        }

        //========================================================================
        static
            void Q5()
        {
            int[] numbers = { 10, 20, 30, 40, 50 };

            Console.WriteLine("Using for loop:");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine(numbers[i]);
            }

            Console.WriteLine("\nUsing foreach loop:");
            foreach (int num in numbers)
            {
                Console.WriteLine(num);
            }

            Console.WriteLine("\nUsing while loop (reverse order):");
            int index = numbers.Length - 1;
            while (index >= 0)
            {
                Console.WriteLine(numbers[index]);
                index--;
            }
            /*
                 Question: Why is foreach preferred for read-only operations on arrays?
                    - foreach is safer and cleaner for read-only access.
                        - It prevents accidental modification of elements.
                            - It automatically handles iteration (no index errors).
                                - Ideal when you just need to *read* elements, not *modify* them.
             */
        }
        //========================================================================
        static void Q6()
        {
            int number;
            bool isValid;

            do
            {
                Console.Write("Enter a positive odd number: ");
                string input = Console.ReadLine();

                // Try to parse input and check if it's positive & odd
                isValid = int.TryParse(input, out number) && number > 0 && number % 2 != 0;

                if (!isValid)
                    Console.WriteLine("❌ Invalid input! Please enter a positive odd number.\n");

            } while (!isValid);

            Console.WriteLine($"✅ Thank you! You entered: {number}");

            // Input validation is important because it prevents errors and crashes,
            // protects against invalid or harmful data, and ensures the program works correctly.

        }
        //========================================================================
        static void Q7()
        {

            int[,] matrix = {
            { 1, 2, 3 },
            { 4, 5, 6 },
            { 7, 8, 9 }
                             };

            Console.WriteLine("Matrix elements:\n");


            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {

                    Console.Write(matrix[i, j] + "\t");
                }
                Console.WriteLine();
            }

            // To format the output of a 2D array for better readability:
            // - Use '\t' (tab) or fixed-width formatting like $"{value,5}" to align columns.
            // - Use Console.WriteLine() after each row to print rows separately.
        }
        //========================================================================
        static void Q8()
        {
            Console.Write("Enter month number (1-12): ");
            int month = int.Parse(Console.ReadLine());

            // Using if-else
            if (month == 1)
                Console.WriteLine("January");
            else if (month == 2)
                Console.WriteLine("February");
            else if (month == 3)
                Console.WriteLine("March");
            else if (month == 4)
                Console.WriteLine("April");
            else if (month == 5)
                Console.WriteLine("May");
            else if (month == 6)
                Console.WriteLine("June");
            else if (month == 7)
                Console.WriteLine("July");
            else if (month == 8)
                Console.WriteLine("August");
            else if (month == 9)
                Console.WriteLine("September");
            else if (month == 10)
                Console.WriteLine("October");
            else if (month == 11)
                Console.WriteLine("November");
            else if (month == 12)
                Console.WriteLine("December");
            else
                Console.WriteLine("Invalid month number!");

            Console.WriteLine("\n--- Using switch statement ---");

            // Using switch
            switch (month)
            {
                case 1: Console.WriteLine("January"); break;
                case 2: Console.WriteLine("February"); break;
                case 3: Console.WriteLine("March"); break;
                case 4: Console.WriteLine("April"); break;
                case 5: Console.WriteLine("May"); break;
                case 6: Console.WriteLine("June"); break;
                case 7: Console.WriteLine("July"); break;
                case 8: Console.WriteLine("August"); break;
                case 9: Console.WriteLine("September"); break;
                case 10: Console.WriteLine("October"); break;
                case 11: Console.WriteLine("November"); break;
                case 12: Console.WriteLine("December"); break;
                default: Console.WriteLine("Invalid month number!"); break;
            }
            // Prefer switch over if-else when:
            // - You are comparing the same variable against many constant values.
            // - It makes the code cleaner and easier to read.
            // - The conditions are discrete (like numbers or enums), not complex logical expressions.
            //
            // Use if-else when:
            // - You need to check complex conditions (>, <, &&, ||, etc.).
            // - The comparisons involve different variables or ranges.


        }
        //========================================================================
        static void Q9()
        {

            int[] numbers = { 5, 2, 9, 1, 5, 6 };

            Console.WriteLine("Original array:");
            Console.WriteLine(string.Join(", ", numbers));

            // Sort the array
            Array.Sort(numbers);
            Console.WriteLine("\nSorted array:");
            Console.WriteLine(string.Join(", ", numbers));

            // Search for a specific value
            int value = 5;
            int firstIndex = Array.IndexOf(numbers, value);
            int lastIndex = Array.LastIndexOf(numbers, value);

            Console.WriteLine($"\nFirst index of {value}: {firstIndex}");
            Console.WriteLine($"Last index of {value}: {lastIndex}");

            // Time Complexity of Array.Sort():
            // - Average and worst case: O(n log n)
             // - Best case (already sorted or nearly sorted): O(n)
        }
        //========================================================================
        static void Q10()
        {
            int[] numbers = { 10, 20, 30, 40, 50 };

            // Using for loop
            int sumFor = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                sumFor += numbers[i];
            }
            Console.WriteLine("Sum using for loop: " + sumFor);

            // Using foreach loop
            int sumForeach = 0;
            foreach (int num in numbers)
            {
                sumForeach += num;
            }
            Console.WriteLine("Sum using foreach loop: " + sumForeach);
            // The 'for' loop is slightly more efficient than 'foreach' for arrays,
            // because it accesses elements by index directly (numbers[i]),
            // while 'foreach' uses an enumerator internally, which adds a small overhead
        }
    }
}