namespace EduHub.Ch02.Notifications;

public class GenericNotificationService : INotificationService
{
    public void Send(string recipient, string subject, string message)
    {
        Console.WriteLine("[GENERIC EMAIL]");
        Console.WriteLine($"To: {recipient}");
        Console.WriteLine($"Subject: {subject}");
        Console.WriteLine($"Message: {message}");
    }
}