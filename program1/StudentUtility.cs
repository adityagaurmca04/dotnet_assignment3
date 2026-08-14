namespace Program1;

public static class StudentUtility
{
    public static double CalculatePercentage(double obtainedMarks, double totalMarks)
    {
        if (totalMarks <= 0) return 0;
        return (obtainedMarks / totalMarks) * 100;
    }

    public static char CalculateGrade(double percentage)
    {
        return percentage switch
        {
            >= 90 => 'A',
            >= 80 => 'B',
            >= 70 => 'C',
            >= 60 => 'D',
            _ => 'F'
        };
    }

    public static double CalculateAttendancePercentage(double attendedClasses, double totalClasses)
    {
        if (totalClasses <= 0) return 0;
        return (attendedClasses / totalClasses) * 100;
    }
}
