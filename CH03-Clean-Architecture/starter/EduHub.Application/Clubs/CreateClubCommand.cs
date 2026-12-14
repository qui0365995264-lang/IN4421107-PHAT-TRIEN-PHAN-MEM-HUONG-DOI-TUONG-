
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Application.Clubs;

public record CreateClubCommand(string Name, string Description);

public class CreateClubCommandHandler
{
    private const int MaxNameLength = 50;
    private readonly IClubRepository _repository;

    public CreateClubCommandHandler(IClubRepository repository)
    {
        _repository = repository;
    }

    public async Task<Club> HandleAsync(CreateClubCommand command, CancellationToken ct = default)
    {
        // TODO 4a: Kiểm tra tên câu lạc bộ không được rỗng hoặc chỉ chứa khoảng trắng
        if (string.IsNullOrWhiteSpace(command.Name))
            throw new ArgumentException("Tên câu lạc bộ không được để trống.", nameof(command.Name));

        // TODO 4b: Kiểm tra tên câu lạc bộ không được dài quá 50 ký tự
        if (command.Name.Length > MaxNameLength)
            throw new ArgumentException("Tên câu lạc bộ không được vượt quá 50 ký tự.", nameof(command.Name));

        // TODO 4c: Tạo câu lạc bộ mới và lưu vào repository
        var club = Club.Create(command.Name, command.Description);
        await _repository.AddAsync(club, ct);

        // TODO 4d: Trả về câu lạc bộ vừa tạo
        return club;
    }
}
