using EduHub.Ch02.Repositories;
using EduHub.Ch02.Logging;
using EduHub.Ch02.Patterns.Strategies;

namespace EduHub.Ch02.Services;

public class ReportService
{
    private readonly IClubRepository _clubRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly IAppLogger _logger;

    public ReportService(
        IClubRepository clubRepository,
        IMemberRepository memberRepository,
        IAppLogger logger)
    {
        _clubRepository = clubRepository;
        _memberRepository = memberRepository;
        _logger = logger;
    }

    public void GenerateReport(IReportStrategy strategy)
    {
        var clubs = _clubRepository.GetAll();

        var reportData = clubs.Select(club =>
            new ClubReportData
            {
                ClubName = club.Name,
                MemberCount =
                    _memberRepository.CountByClubId(club.Id)
            }).ToList();

        strategy.Generate(reportData);

        _logger.Log("Club report generated successfully.");
    }
}