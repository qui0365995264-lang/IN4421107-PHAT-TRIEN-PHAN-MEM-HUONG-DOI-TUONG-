
using EduHub.Application.Clubs;
using EduHub.Domain.Interfaces;
using EduHub.Infrastructure.Repositories;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ── Đăng ký services (Dependency Injection) ──────────────────────────────

// TODO 6a: Đăng ký repository quản lý câu lạc bộ
builder.Services.AddScoped<IClubRepository, InMemoryClubRepository>();

// TODO 6b: Đăng ký repository quản lý thành viên
builder.Services.AddScoped<IMemberRepository, InMemoryMemberRepository>();

// TODO 6c: Đăng ký 4 handler xử lý các chức năng câu lạc bộ
builder.Services.AddScoped<GetClubsQueryHandler>();
builder.Services.AddScoped<GetClubByIdQueryHandler>();
builder.Services.AddScoped<CreateClubCommandHandler>();
builder.Services.AddScoped<DeleteClubCommandHandler>();

// Đăng ký dịch vụ Controller
builder.Services.AddControllers();

// Đăng ký dịch vụ khám phá các API endpoint
builder.Services.AddEndpointsApiExplorer();

// TODO 7: Cấu hình Swagger
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "EduHub API",
        Version = "v1"
    });
});

var app = builder.Build();

// ── Middleware pipeline ───────────────────────────────────────────────────

// Bật Swagger khi ứng dụng chạy ở môi trường Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Ánh xạ các Controller thành API endpoint
app.MapControllers();

app.Run();
