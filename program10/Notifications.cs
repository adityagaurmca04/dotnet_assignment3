namespace Program10;

public abstract class Notification
{
    public abstract void SendNotification();
}

public class EmailNotification : Notification
{
    public string Recipient { get; }
    public string Subject { get; }
    public string Body { get; }

    public EmailNotification(string recipient, string subject, string body)
    {
        Recipient = recipient;
        Subject = subject;
        Body = body;
    }

    public override void SendNotification()
    {
        Console.WriteLine($"Email sent to {Recipient} with subject '{Subject}': {Body}");
    }
}

public sealed class SmsNotification : Notification
{
    public string PhoneNumber { get; }
    public string Message { get; }

    public SmsNotification(string phoneNumber, string message)
    {
        PhoneNumber = phoneNumber;
        Message = message;
    }

    public override void SendNotification()
    {
        Console.WriteLine($"SMS sent to {PhoneNumber}: {Message}");
    }
}
