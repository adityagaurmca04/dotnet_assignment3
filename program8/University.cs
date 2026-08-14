namespace Program8;

public class University
{
    public string Name { get; }

    public University(string name)
    {
        Name = name;
    }

    public class Department
    {
        public string Name { get; }
        public string HodName { get; }
        public int FacultyCount { get; }

        public Department(string name, string hodName, int facultyCount)
        {
            Name = name;
            HodName = hodName;
            FacultyCount = facultyCount;
        }

        public void DisplayDepartmentInfo()
        {
            Console.WriteLine($"Department: {Name}");
            Console.WriteLine($"HOD: {HodName}");
            Console.WriteLine($"Faculty Members: {FacultyCount}");
        }
    }
}
