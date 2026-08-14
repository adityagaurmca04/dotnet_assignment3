using System;
using Program8;

Console.WriteLine("========================================");
Console.WriteLine("        ASSIGNMENT 8: NESTED CLASSES    ");
Console.WriteLine("========================================\n");

University university = new University("National University");
University.Department csDept = new University.Department("Computer Science", "Dr. Alan Turing", 25);

Console.WriteLine($"University Name: {university.Name}");
csDept.DisplayDepartmentInfo();

Console.WriteLine("\n========================================");
