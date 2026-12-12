namespace EduHub.Ch02.Domain;

/// <summary>Sự kiện của CLB, kèm danh sách đăng ký và check-in.</summary>
public class Event
{
    public Guid Id { get; set; }
    public Guid ClubId { get; set; }
    public required string Title { get; set; }
    public DateTime Date { get; set; }

    public HashSet<Guid> RegisteredMemberIds { get; } = new();
    public HashSet<Guid> CheckedInMemberIds { get; } = new();

    // TODO (Nhiệm vụ 4): đăng ký tham dự; trả về false nếu thành viên đã đăng ký trước đó.

    // Đăng ký thành viên tham gia sự kiện.
    // HashSet.Add trả về false nếu ID đã tồn tại.
    public bool Register(Guid memberId)
    {
       return RegisteredMemberIds.Add(memberId);
    }

    // TODO (Nhiệm vụ 4): chỉ thành viên đã đăng ký mới được check-in,
    // ngược lại ném InvalidOperationException.

    // Chỉ cho phép check-in khi thành viên đã đăng ký.
    public void CheckIn(Guid memberId)
    {
       if (!RegisteredMemberIds.Contains(memberId))
        {
            throw new InvalidOperationException(
                "Member must register before checking in");
        }

        CheckedInMemberIds.Add(memberId);
    }
}

