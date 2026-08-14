namespace Program4;

public sealed class EmployeePayroll
{
    public string Name { get; }
    public decimal BaseSalary { get; }
    public decimal Allowance { get; }
    public decimal Deductions { get; }

    public EmployeePayroll(string name, decimal baseSalary, decimal allowance, decimal deductions)
    {
        Name = name;
        BaseSalary = baseSalary;
        Allowance = allowance;
        Deductions = deductions;
    }

    public decimal CalculateTax()
    {
        decimal grossSalary = BaseSalary + Allowance;
        return grossSalary * 0.10m;
    }

    public decimal CalculateNetSalary()
    {
        decimal grossSalary = BaseSalary + Allowance;
        decimal tax = CalculateTax();
        return grossSalary - Deductions - tax;
    }

    public void DisplayPayrollDetails()
    {
        decimal grossSalary = BaseSalary + Allowance;
        decimal tax = CalculateTax();
        decimal netSalary = CalculateNetSalary();

        Console.WriteLine($"Employee Name: {Name}");
        Console.WriteLine($"Base Salary: {BaseSalary:C}");
        Console.WriteLine($"Allowance: {Allowance:C}");
        Console.WriteLine($"Deductions: {Deductions:C}");
        Console.WriteLine($"Gross Salary: {grossSalary:C}");
        Console.WriteLine($"Calculated Tax (10% of Gross): {tax:C}");
        Console.WriteLine($"Net Salary: {netSalary:C}");
    }
}
