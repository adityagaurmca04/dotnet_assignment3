namespace Program5;

public partial class Vehicle
{
    public string Make { get; }
    public string Model { get; }
    public int Year { get; }

    public Vehicle(string make, string model, int year)
    {
        Make = make;
        Model = model;
        Year = year;
    }
}
