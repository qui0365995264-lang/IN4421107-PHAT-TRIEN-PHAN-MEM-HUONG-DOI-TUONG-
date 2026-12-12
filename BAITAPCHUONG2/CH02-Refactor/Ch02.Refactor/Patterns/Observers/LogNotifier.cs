
using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;

namespace EduHub.Ch02.Patterns.Observers;

// Observer chịu trách nhiệm ghi nhật ký sự kiện.
public class LogNotifier : IEventObserver
{
    private readonly IAppLogger _logger;

    public LogNotifier(IAppLogger logger)
    {
        _logger = logger;
    }

    public void OnEventCreated(
        Event ev,
        Club club,
        IReadOnlyCollection<Member> members)
    {
        _logger.Log(
            $"Event created: {ev.Title} | Club: {club.Name} | Members: {members.Count}");
    }
}
