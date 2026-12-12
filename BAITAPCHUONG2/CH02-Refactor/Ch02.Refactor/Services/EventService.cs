
using EduHub.Ch02.Domain;
using EduHub.Ch02.Patterns.Observers;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Services;

public class EventService
{
    private readonly IEventRepository _eventRepository;
    private readonly IClubRepository _clubRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly IEnumerable<IEventObserver> _observers;

    public EventService(
        IEventRepository eventRepository,
        IClubRepository clubRepository,
        IMemberRepository memberRepository,
        IEnumerable<IEventObserver> observers)
    {
        _eventRepository = eventRepository;
        _clubRepository = clubRepository;
        _memberRepository = memberRepository;
        _observers = observers;
    }

    // Tạo sự kiện và thông báo cho các Observer đã đăng ký.
    public Event CreateEvent(
        Guid clubId,
        string title,
        DateTime date)
    {
        // Kiểm tra câu lạc bộ tồn tại.
        var club = _clubRepository.GetById(clubId)
            ?? throw new InvalidOperationException("Club not found");

        // Tạo sự kiện mới.
        var ev = new Event
        {
            Id = Guid.NewGuid(),
            ClubId = clubId,
            Title = title,
            Date = date
        };

        // Lưu sự kiện.
        _eventRepository.Add(ev);

        // Lấy danh sách thành viên của câu lạc bộ.
        var members = _memberRepository.GetByClubId(clubId);

        // Thông báo cho tất cả Observer đã đăng ký.
        foreach (var observer in _observers)
        {
            observer.OnEventCreated(ev, club, members);
        }

        return ev;
    }

    // Lấy danh sách sự kiện.
    public List<Event> GetAllEvents()
    {
        return _eventRepository.GetAll();
    }
}
