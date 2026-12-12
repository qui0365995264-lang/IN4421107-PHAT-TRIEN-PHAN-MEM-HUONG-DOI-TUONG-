
namespace EduHub.Ch02.Notifications;

public class ConsoleNotificationService : INotificationService
{
    public void Send(string recipient, string subject, string message)
    {
        Console.WriteLine(
            $"Notification to: {recipient}");

        Console.WriteLine(
            $"Subject: {subject}");

        Console.WriteLine(
            $"Message: {message}");
    }
}
