using EduHub.Ch02.Services;

namespace EduHub.Ch02.Patterns.Strategies;

public class ConsoleReportStrategy : IReportStrategy
{
    public void Generate(IEnumerable<ClubReportData> data)
    {
        Console.WriteLine("===== CLUB REPORT =====");

        foreach (var item in data)
        {
            Console.WriteLine(
                $"Club: {item.ClubName} | Members: {item.MemberCount}");
        }
    }
}