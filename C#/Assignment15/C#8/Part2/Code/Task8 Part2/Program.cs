using System;
using System.Collections.Generic;
using Task8_Part2;

class Program
{
    static void Main()
    {
        
        Console.WriteLine("Square Series:");
        PrintTenShapes(new SquareSeries());

        Console.WriteLine("\nCircle Series:");
        PrintTenShapes(new CircleSeries());

        
        Shape[] shapes = {
            new Shape { Name = "Square", Area = 25 },
            new Shape { Name = "Circle", Area = 78.5 },
            new Shape { Name = "Rectangle", Area = 40 }
        };

        Array.Sort(shapes);
        Console.WriteLine("\nShapes sorted by area:");
        foreach (var s in shapes)
            Console.WriteLine($"{s.Name}: {s.Area}");

        
        var rect = new Rectangle { Dimension1 = 5, Dimension2 = 10 };
        var tri = new Triangle { Dimension1 = 4, Dimension2 = 3 };
        Console.WriteLine($"\nRectangle Area: {rect.CalculateArea()}");
        Console.WriteLine($"Triangle Area: {tri.CalculateArea()}");

       
        var factory = new ShapeFactory();
        var newRect = factory.CreateShape("rectangle", 2, 6);
        Console.WriteLine($"\nFactory created Rectangle Area: {newRect.CalculateArea()}");
    }

    static void PrintTenShapes(IShapeSeries series)
    {
        for (int i = 0; i < 10; i++)
        {
            series.GetNextArea();
            Console.WriteLine(series.CurrentShapeArea);
        }
    }
}

