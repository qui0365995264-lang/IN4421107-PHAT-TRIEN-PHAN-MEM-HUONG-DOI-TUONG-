namespace EduHub.Ch02.Notifications;

public class YahooNotificationService : INotificationService
{
    public void Send(string recipient, string subject, string message)
    {
        Console.WriteLine("[YAHOO]");
        Console.WriteLine($"To: {recipient}");
        Console.WriteLine($"Subject: {subject}");
        Console.WriteLine($"Message: {message}");
    }
}