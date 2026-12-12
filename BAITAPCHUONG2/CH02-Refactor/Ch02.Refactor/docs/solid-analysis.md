# PHÂN TÍCH VI PHẠM SOLID TRONG CLUBMANAGER

## 1. Single Responsibility Principle (SRP)

**Vị trí: ClubManager.cs – dòng 35–64, method CreateClub().**

Vi phạm: Method CreateClub() đảm nhận nhiều trách nhiệm:
- Kiểm tra tính hợp lệ của tên câu lạc bộ.
- Tạo và lưu câu lạc bộ.
- Ghi nhật ký hoạt động.
- Gửi thông báo cho chủ nhiệm câu lạc bộ.

Hậu quả: Khi thay đổi quy tắc kiểm tra, cách lưu dữ liệu hoặc phương thức thông báo, phải chỉnh sửa cùng một method. Điều này làm tăng độ phức tạp và khó bảo trì.

**Vị trí: ClubManager.cs – dòng 67–84, method AddMemberToClub().**

Vi phạm: Method vừa quản lý việc thêm thành viên, vừa ghi log và gửi thông báo.

Hậu quả: Một method có quá nhiều trách nhiệm, khó kiểm thử độc lập.

## 2. Open/Closed Principle (OCP)

**Vị trí: ClubManager.cs – dòng 52–64.**

Vi phạm: Sử dụng các câu lệnh if/else để xác định loại thông báo dựa trên địa chỉ email.

Hậu quả: Khi muốn bổ sung phương thức thông báo mới như SMS hoặc Slack, phải sửa code hiện tại. Nên sử dụng Factory để tạo dịch vụ thông báo phù hợp.

**Vị trí: ClubManager.cs – dòng 103–111, method PrintClubReport().**

Vi phạm: Phương thức xuất báo cáo được viết cố định bằng Console.WriteLine().

Hậu quả: Khi muốn bổ sung xuất báo cáo CSV, phải sửa method hiện tại. Nên sử dụng Strategy Pattern.

## 3. Dependency Inversion Principle (DIP)

**Vị trí: ClubManager.cs – dòng 48, 79, 94, 111.**

Vi phạm: Các method sử dụng trực tiếp File.AppendAllText() để ghi dữ liệu vào file.

Hậu quả: Logic nghiệp vụ phụ thuộc vào cách ghi log cụ thể, gây khó khăn khi thay đổi sang Console Logger hoặc một hệ thống ghi log khác.

Giải pháp: Tạo interface IAppLogger và sử dụng Dependency Injection thông qua constructor.

## 4. Interface Segregation Principle (ISP)

**Vị trí: ClubManager.cs – toàn bộ class ClubManager.**

Vi phạm: Một class duy nhất đảm nhận nhiều nhóm chức năng khác nhau như quản lý câu lạc bộ, thành viên, sự kiện, báo cáo và thông báo.

Hậu quả: Các chức năng bị phụ thuộc vào nhau, khó tái sử dụng và khó mở rộng độc lập.

Giải pháp: Chia thành các thành phần chuyên biệt như IClubRepository, ClubService, EventService và ReportService.

## 5. Tổng kết hướng refactoring

Để khắc phục các vấn đề trên, dự án sẽ được tổ chức lại theo hướng:

- SRP: Tách trách nhiệm quản lý CLB, sự kiện, báo cáo và thông báo.
- OCP: Sử dụng Factory, Strategy và Observer để mở rộng chức năng.
- LSP: Các lớp triển khai interface phải tuân thủ đúng hợp đồng đã định nghĩa.
- ISP: Thiết kế các interface nhỏ, chuyên biệt.
- DIP: Các service phụ thuộc vào interface thay vì lớp triển khai cụ thể.

Mục tiêu là giúp hệ thống dễ bảo trì, dễ kiểm thử và dễ mở rộng.
