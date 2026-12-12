using EduHub.Ch02.Services;

namespace EduHub.Ch02.Patterns.Strategies;

public class CsvReportStrategy : IReportStrategy
{
    private readonly string _filePath;

    public CsvReportStrategy(string filePath = "club-report.csv")
    {
        _filePath = filePath;
    }

    public void Generate(IEnumerable<ClubReportData> data)
    {
        var lines = new List<string>
        {
            "ClubName,MemberCount"
        };

        foreach (var item in data)
        {
            lines.Add($"\"{item.ClubName.Replace("\"", "\"\"")}\",{item.MemberCount}");
        }

        File.WriteAllLines(_filePath, lines);

        Console.WriteLine($"CSV report saved to: {_filePath}");
    }
}