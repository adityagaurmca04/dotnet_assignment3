using System;
using Program7;

Console.WriteLine("========================================");
Console.WriteLine("        ASSIGNMENT 7: REPOSITORY<T>     ");
Console.WriteLine("========================================\n");

Repository<Student> studentRepo = new Repository<Student>();
studentRepo.Add(new Student(101, "Charlie"));
studentRepo.Add(new Student(102, "David"));

Repository<Employee> employeeRepo = new Repository<Employee>();
employeeRepo.Add(new Employee("Bob Johnson", 55000.00m));

Console.WriteLine("Students retrieved from repository:");
foreach (var s in studentRepo.GetAll())
{
    Console.WriteLine($" - {s.Name} (Roll: {s.RollNumber})");
}

Console.WriteLine("\nEmployees retrieved from repository:");
foreach (var emp in employeeRepo.GetAll())
{
    Console.WriteLine($" - {emp.Name} (Salary: {emp.Salary:C})");
}

Console.WriteLine("\n========================================");

namespace Program7
{
    public record Student(int RollNumber, string Name);
    public record Employee(string Name, decimal Salary);
}
