using C_Task10;
using System;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("===== 1) EmployeeSortBySalary =====");
        EmployeeSortBySalary.DisplaySorted();

        Console.WriteLine("\n===== 2) SortingTwoDescending =====");
        SortingTwoDescending.SortDescending();

        Console.WriteLine("\n===== 3) StringSortByLength =====");
        StringSortByLength.SortByLength();

        Console.WriteLine("\n===== 4) ManagerSort =====");
        ManagerSort.DisplaySorted();

        Console.WriteLine("\n===== 5) EmployeeNameLengthFunc =====");
        EmployeeNameLengthFunc.CompareByNameLength();

        Console.WriteLine("\n===== 6) AnonymousIntSort =====");
        AnonymousIntSort.SortAnonymous();

        Console.WriteLine("\n===== 7) LambdaIntSort =====");
        LambdaIntSort.SortLambda();

        Console.WriteLine("\n===== 8) GenericSwap =====");
        GenericSwap.Demo();

        Console.WriteLine("\n===== 9) MultiCriteriaSortEmployee =====");
        MultiCriteriaSortEmployee.SortBySalaryThenName();

        Console.WriteLine("\n===== 10) DefaultValueExample =====");
        DefaultValueExample.Demo();

        Console.WriteLine("\n===== 11) CloneEmployeeArray =====");
        CloneEmployeeArray.Demo();

        Console.WriteLine("\n===== 12) StringFuncTransform =====");
        StringFuncTransform.Run();

        Console.WriteLine("\n===== 13) MathOperationDelegate =====");
        MathOperationDelegate.Run();

        Console.WriteLine("\n===== 14) GenericDelegateTransform =====");
        GenericDelegateTransform.Run();

        Console.WriteLine("\n===== 15) FuncSquareExample =====");
        FuncSquareExample.Run();

        Console.WriteLine("\n===== 16) ActionPrintString =====");
        ActionPrintString.Run();

        Console.WriteLine("\n===== 17) PredicateEvenExample =====");
        PredicateEvenExample.Run();

        Console.WriteLine("\n===== 18) AnonymousFilterString =====");
        AnonymousFilterString.Run();

        Console.WriteLine("\n===== 19) AnonymousMathOperation =====");
        AnonymousMathOperation.Run();

        Console.WriteLine("\n===== 20) LambdaFilterString =====");
        LambdaFilterString.Run();

        Console.WriteLine("\n===== 21) LambdaMathOperation =====");
        LambdaMathOperation.Run();

        Console.WriteLine("\n===== END =====");
    }
}
