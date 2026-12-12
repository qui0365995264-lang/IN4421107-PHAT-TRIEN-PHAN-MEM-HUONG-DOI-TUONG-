
using EduHub.Ch02.Domain;
using EduHub.Ch02.Notifications;

namespace EduHub.Ch02.Patterns.Observers;

// Observer chịu trách nhiệm thông báo cho thành viên.
public class EmailNotifier : IEventObserver
{
    private readonly INotificationService _notificationService;

    public EmailNotifier(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    public void OnEventCreated(
        Event ev,
        Club club,
        IReadOnlyCollection<Member> members)
    {
        foreach (var member in members)
        {
            _notificationService.Send(
                member.Email,
                "New club event",
                $"New event '{ev.Title}' at {club.Name}. Date: {ev.Date:dd/MM/yyyy}");
        }
    }
}
