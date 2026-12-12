using EduHub.Ch02.Services;

namespace EduHub.Ch02.Patterns.Strategies;

public interface IReportStrategy
{
    void Generate(IEnumerable<ClubReportData> data);
}