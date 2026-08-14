namespace Program9;

public static class AppConfig
{
    public static string ConnectionString { get; set; } = "Server=localhost;Database=DefaultDb;Trusted_Connection=True;";
    public static string AppName { get; set; } = "MyApplication";
    public static int MaxConnections { get; set; } = 100;
}
