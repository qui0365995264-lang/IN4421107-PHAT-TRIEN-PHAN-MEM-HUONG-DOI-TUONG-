
namespace EduHub.Ch02.Logging;

// Lớp thực hiện ghi nhật ký vào file.
public class FileAppLogger : IAppLogger
{
    private readonly string _filePath;

    public FileAppLogger(string filePath = "club-log.txt")
    {
        _filePath = filePath;
    }

    public void Log(string message)
    {
        string logMessage =
            $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}";

        File.AppendAllText(_filePath, logMessage);
    }
}
