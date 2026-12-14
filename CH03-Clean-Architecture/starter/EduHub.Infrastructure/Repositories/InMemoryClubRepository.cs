
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Infrastructure.Repositories;

/// <summary>
/// Kho CLB lưu tạm trong bộ nhớ — dùng cho Chương 3 khi chưa có database.
/// Chương 4 sẽ thay bằng bản dùng EF Core và PostgreSQL.
/// </summary>
public class InMemoryClubRepository : IClubRepository
{
    // static: repository đăng ký Scoped (mỗi request một bản mới) nhưng dữ liệu phải sống suốt vòng đời ứng dụng.
    private static readonly List<Club> _clubs = new();

    public Task<IEnumerable<Club>> GetAllAsync(CancellationToken ct = default)
    {
        // TODO 1a: Trả về bản sao danh sách câu lạc bộ.
        return Task.FromResult<IEnumerable<Club>>(_clubs.ToList());
    }

    public Task<Club?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        // TODO 1b: Tìm câu lạc bộ theo Id, không tìm thấy thì trả về null.
        var club = _clubs.FirstOrDefault(c => c.Id == id);

        return Task.FromResult(club);
    }

    public Task AddAsync(Club club, CancellationToken ct = default)
    {
        // TODO 1c: Thêm câu lạc bộ vào danh sách.
        _clubs.Add(club);

        return Task.CompletedTask;
    }

    public Task UpdateAsync(Club club, CancellationToken ct = default)
    {
        // TODO 1d: Tìm câu lạc bộ cũ theo Id.
        var index = _clubs.FindIndex(c => c.Id == club.Id);

        // Không tìm thấy thì thông báo lỗi.
        if (index == -1)
        {
            throw new KeyNotFoundException(
                $"Không tìm thấy câu lạc bộ có Id: {club.Id}");
        }

        // Thay thế câu lạc bộ cũ bằng câu lạc bộ mới.
        _clubs[index] = club;

        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        // TODO 1e: Tìm câu lạc bộ cần xóa.
        var club = _clubs.FirstOrDefault(c => c.Id == id);

        // Không tìm thấy thì thông báo lỗi.
        if (club == null)
        {
            throw new KeyNotFoundException(
                $"Không tìm thấy câu lạc bộ có Id: {id}");
        }

        // Xóa câu lạc bộ khỏi danh sách.
        _clubs.Remove(club);

        return Task.CompletedTask;
    }
}
