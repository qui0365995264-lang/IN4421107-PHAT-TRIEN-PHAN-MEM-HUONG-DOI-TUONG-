
using EduHub.Ch02.Domain;
using EduHub.Ch02.Repositories;
using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Services;
using EduHub.Ch02.Patterns.Observers;
using EduHub.Ch02.Patterns.Strategies;

// 1. Khởi tạo Logger
var logger = new FileAppLogger();

// 2. Khởi tạo Repository
// Sử dụng Decorator để bổ sung chức năng ghi log.
IClubRepository clubRepository =
    new LoggingClubRepository(
        new InMemoryClubRepository(),
        logger);

IMemberRepository memberRepository =
    new InMemoryMemberRepository();

IEventRepository eventRepository =
    new InMemoryEventRepository();

// 3. Khởi tạo Factory
INotificationServiceFactory notificationFactory =
    new NotificationServiceFactory();

// 4. Khởi tạo ClubService
var clubService = new ClubService(
    clubRepository,
    memberRepository,
    logger,
    notificationFactory);

// 5. Tạo Observer
var observers = new List<IEventObserver>
{
    new EmailNotifier(new ConsoleNotificationService()),
    new LogNotifier(logger)
};

// 6. Khởi tạo EventService
var eventService = new EventService(
    eventRepository,
    clubRepository,
    memberRepository,
    observers);

// 7. Khởi tạo ReportService
var reportService = new ReportService(
    clubRepository,
    memberRepository,
    logger);

// ==========================================
// CHẠY THỬ CHƯƠNG TRÌNH
// ==========================================

Console.WriteLine("===== EDUHUB - CLUB MANAGEMENT =====");

// Tạo câu lạc bộ
var club = clubService.CreateClub(
    "Tech Club",
    "Câu lạc bộ công nghệ",
    "president@gmail.com");

// Thêm thành viên
var member = clubService.AddMemberToClub(
    club.Id,
    "Nguyễn Văn A",
    "a@student.dthu.edu.vn");

// Tạo sự kiện
eventService.CreateEvent(
    club.Id,
    "Workshop SOLID",
    new DateTime(2026, 11, 20));

// Xuất báo cáo Console
Console.WriteLine("\n===== CONSOLE REPORT =====");

reportService.GenerateReport(
    new ConsoleReportStrategy());

// Xuất báo cáo CSV
Console.WriteLine("\n===== CSV REPORT =====");

reportService.GenerateReport(
    new CsvReportStrategy());

// Kết thúc
Console.WriteLine("\nChương trình đã chạy hoàn tất.");
