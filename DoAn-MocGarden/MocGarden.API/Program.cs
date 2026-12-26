/*
 * Ho ten sinh vien: Phung Van Hieu
 * Ma sinh vien: 2124110192
 * Do an: Thiet ke va Lap trinh Phan mem Quan ly Kho hang va Ban hang da tang - Tiem Rau cu qua sach Moc Garden
 * Mo ta: Entry point Backend API trung tam + Cong Web Truy xuat QR Mobile (/trace/{code})
 */
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MocGarden.API.Data;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var jwtSecret = builder.Configuration["JwtSettings:Secret"] ?? "MocGardenEnterpriseDigitalStampAndJwtSecretKey2026!!";
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<MocGardenDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddCors(opt =>
{
    opt.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Mộc Garden Enterprise API (Đa tầng - Dấu mộc số QC - QR Traceability)",
        Version = "v1",
        Description = "Đồ án Quản lý Kho hàng đa tầng FEFO, Kiểm soát 3 nguồn hàng, Dấu mộc số QC & Truy xuất QR - SV: Phùng Văn Hiếu (2124110192)"
    });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Name = "Authorization",
        Description = "Đăng nhập /api/auth/login để lấy JWT Token rồi dán vào đây."
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new List<string>()
        }
    });
});

var app = builder.Build();

// Hỗ trợ xuất nhanh toàn bộ T-SQL DDL + Seed Data ra file .sql khi truyền tham số --export-sql <path>
if (args.Length >= 2 && args[0] == "--export-sql")
{
    using var exportScope = app.Services.CreateScope();
    var exportDb = exportScope.ServiceProvider.GetRequiredService<MocGardenDbContext>();
    string header =
        "-- =============================================================================\r\n" +
        "-- Ho ten sinh vien: Phung Van Hieu | MSSV: 2124110192\r\n" +
        "-- Do an: Thiet ke va Lap trinh Phan mem Quan ly Kho hang va Ban hang da tang\r\n" +
        "-- Chu de: Tiem Rau cu qua sach Moc Garden (CSDL: PhungVanHieuMocGardenEnterpriseDb)\r\n" +
        "-- =============================================================================\r\n" +
        "IF DB_ID(N'PhungVanHieuMocGardenEnterpriseDb') IS NULL\r\n" +
        "    CREATE DATABASE [PhungVanHieuMocGardenEnterpriseDb];\r\n" +
        "GO\r\n" +
        "USE [PhungVanHieuMocGardenEnterpriseDb];\r\n" +
        "GO\r\n\r\n";
    string ddl = exportDb.Database.GenerateCreateScript() + EnterpriseStoredProcedureInitializer.BuildSqlFooter();
    Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(args[1]))!);
    File.WriteAllText(args[1], header + ddl, new UTF8Encoding(false));
    Console.WriteLine($"Exported SQL script to: {args[1]}");
    return;
}

// Tự động tạo CSDL và nạp dữ liệu mẫu nếu SQL Server đang hoạt động và DB chưa tồn tại
using (var scope = app.Services.CreateScope())
{
    try
    {
        if (!string.IsNullOrWhiteSpace(connectionString))
        {
            var probeBuilder = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(connectionString)
            {
                InitialCatalog = "master",
                ConnectTimeout = 2,
                ConnectRetryCount = 0
            };
            using var probe = new Microsoft.Data.SqlClient.SqlConnection(probeBuilder.ConnectionString);
            probe.Open();
            probe.Close();

            var db = scope.ServiceProvider.GetRequiredService<MocGardenDbContext>();
            db.Database.EnsureCreated();
            EnterpriseStoredProcedureInitializer.EnsureStoredProcedures(connectionString, app.Logger);
        }
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning("Chưa thể tự động khởi tạo CSDL khi khởi chạy (kiểm tra SQL Server hoặc chạy script SQL): {Message}", ex.Message);
    }
}

app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Mộc Garden Enterprise API v1"));

app.UseCors();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Phục vụ Trang Web Truy xuất nguồn gốc Mobile Web khi khách hàng quét mã QR bằng camera điện thoại
string traceHtmlPath = Path.Combine(app.Environment.WebRootPath ?? Path.Combine(app.Environment.ContentRootPath, "wwwroot"), "trace.html");
app.MapGet("/trace", () => Results.File(traceHtmlPath, "text/html; charset=utf-8"));
app.MapGet("/trace/{code}", (string code) => Results.File(traceHtmlPath, "text/html; charset=utf-8"));

app.Run();
