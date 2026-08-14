using System;
using Program3;

Console.WriteLine("========================================");
Console.WriteLine("        ASSIGNMENT 3: ABSTRACT SHAPES   ");
Console.WriteLine("========================================\n");

Shape circle = new Circle(5.0);
Shape rectangle = new Rectangle(4.0, 6.0);

Console.WriteLine($"Circle Radius: 5.0 -> Area: {circle.CalculateArea():F2}");
Console.WriteLine($"Rectangle: 4.0 x 6.0 -> Area: {rectangle.CalculateArea():F2}");

Console.WriteLine("\n========================================");
