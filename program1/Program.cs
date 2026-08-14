using System;
using Program1;

Console.WriteLine("========================================");
Console.WriteLine("        ASSIGNMENT 1: STUDENTUTILITY    ");
Console.WriteLine("========================================\n");

double marksObtained = 425;
double totalMarks = 500;
double percentage = StudentUtility.CalculatePercentage(marksObtained, totalMarks);
char grade = StudentUtility.CalculateGrade(percentage);
double attendance = StudentUtility.CalculateAttendancePercentage(36, 40);

Console.WriteLine($"Obtained {marksObtained}/{totalMarks} Marks. Percentage: {percentage}%, Grade: {grade}");
Console.WriteLine($"Attendance: 36/40 classes -> {attendance}%");
Console.WriteLine("========================================");