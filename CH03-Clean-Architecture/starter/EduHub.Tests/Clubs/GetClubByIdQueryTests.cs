
using EduHub.Application.Clubs;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using Moq;

namespace EduHub.Tests.Clubs;

public class GetClubByIdQueryTests
{
    [Fact]
    public async Task GetClubById_WhenClubExists_ReturnsClub()
    {
        // Arrange: Tạo dữ liệu câu lạc bộ mẫu
        var club = Club.Create(
            "Tech Club",
            "Câu lạc bộ công nghệ");

        var mockRepo = new Mock<IClubRepository>();

        // Thiết lập repository trả về câu lạc bộ khi tìm đúng Id
        mockRepo.Setup(r => r.GetByIdAsync(club.Id, default))
                .ReturnsAsync(club);

        var handler = new GetClubByIdQueryHandler(mockRepo.Object);
        var query = new GetClubByIdQuery(club.Id);

        // Act: Gọi handler lấy câu lạc bộ
        var result = await handler.HandleAsync(query);

        // Assert: Kiểm tra kết quả
        Assert.NotNull(result);
        Assert.Equal(club.Id, result.Id);
        Assert.Equal("Tech Club", result.Name);

        // Xác nhận repository được gọi đúng một lần
        mockRepo.Verify(
            r => r.GetByIdAsync(club.Id, default),
            Times.Once);
    }
}
