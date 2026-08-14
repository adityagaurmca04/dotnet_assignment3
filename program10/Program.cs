using System;
using Program10;

Console.WriteLine("========================================");
Console.WriteLine("        ASSIGNMENT 10: NOTIFICATIONS    ");
Console.WriteLine("========================================\n");

Notification email = new EmailNotification("aditya@example.com", "Assignment Complete", "Hi Aditya, assignment 3 has been completed!");
Notification sms = new SmsNotification("+1234567890", "Your verification code is 4829.");

email.SendNotification();
sms.SendNotification();

Console.WriteLine("\n========================================");
