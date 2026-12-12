namespace EduHub.Ch02.Notifications;

public class NotificationServiceFactory : INotificationServiceFactory
{
    public INotificationService Create(NotificationChannel channel)
    {
        return channel switch
        {
            NotificationChannel.Gmail =>
                new GmailNotificationService(),

            NotificationChannel.Yahoo =>
                new YahooNotificationService(),

            NotificationChannel.Generic =>
                new GenericNotificationService(),

            _ => throw new ArgumentException(
                "Notification channel không hợp lệ.")
        };
    }
}