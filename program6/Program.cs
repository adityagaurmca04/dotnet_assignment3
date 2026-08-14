using System;
using Program6;

Console.WriteLine("========================================");
Console.WriteLine("        ASSIGNMENT 6: STUDENT RECORD    ");
Console.WriteLine("========================================\n");

StudentRecord student1 = new StudentRecord(101, "Charlie", "MCA", 3);
StudentRecord student2 = new StudentRecord(101, "Charlie", "MCA", 3);
StudentRecord student3 = new StudentRecord(102, "Charlie", "MCA", 3);

Console.WriteLine($"Student 1: {student1}");
Console.WriteLine($"Student 2: {student2}");
Console.WriteLine($"Student 3: {student3}\n");

Console.WriteLine($"student1 == student2 (same values): {student1 == student2}");
Console.WriteLine($"student1 == student3 (different values): {student1 == student3}");

Console.WriteLine("\n========================================");
