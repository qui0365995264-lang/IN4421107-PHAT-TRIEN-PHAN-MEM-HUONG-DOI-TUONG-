
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Patterns.Observers;

// Interface chung cho các đối tượng theo dõi sự kiện.
public interface IEventObserver
{
    void OnEventCreated(
        Event ev,
        Club club,
        IReadOnlyCollection<Member> members);
}
