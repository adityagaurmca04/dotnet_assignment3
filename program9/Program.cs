using System;
using Program9;

Console.WriteLine("========================================");
Console.WriteLine("        ASSIGNMENT 9: APPCONFIG         ");
Console.WriteLine("========================================\n");

Console.WriteLine($"App Name: {AppConfig.AppName}");
Console.WriteLine($"Connection String: {AppConfig.ConnectionString}");
Console.WriteLine($"Max Connections: {AppConfig.MaxConnections}\n");

AppConfig.MaxConnections = 200;
Console.WriteLine($"Updated Max Connections: {AppConfig.MaxConnections}");

Console.WriteLine("\n========================================");
