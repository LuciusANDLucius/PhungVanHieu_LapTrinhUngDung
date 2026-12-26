/*
 * Ho ten sinh vien: Phung Van Hieu
 * Ma sinh vien: 2124110192
 * Chu de: Tiem Rau cu qua sach Moc Garden - Buoi 5 (ADO.NET, Stored Procedure & ACID POS)
 */
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MiniSupermarket.API.Data;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Cấu hình dịch vụ xác thực JWT Bearer
var jwtSecret = builder.Configuration["JwtSettings:Secret"] ?? "SupermarketSecretKeyDoAnMonHoc2026SecureString!!";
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
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtSecret)),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});

// Lấy chuỗi kết nối từ appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Đăng ký DbContext sử dụng SQL Server qua cơ chế Dependency Injection (DI)
builder.Services.AddDbContext<SupermarketDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Mộc Garden API - Buổi 5 (ADO.NET, SP & ACID POS)", Version = "v1", Description = "API quản lý kho hàng, báo cáo Stored Procedure và thanh toán POS SqlTransaction - SV: Phùng Văn Hiếu (2124110192)" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Name = "Authorization",
        Description = "Gọi POST /api/auth/login để lấy token, sau đó dán token vào đây (không cần gõ chữ 'Bearer')."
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

// Tự động tạo CSDL (Migrate 6 bảng + Seed >=15 dòng/bảng) và đồng bộ 3 Stored Procedures Buổi 5 khi SQL Server sẵn sàng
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

            var db = scope.ServiceProvider.GetRequiredService<SupermarketDbContext>();
            db.Database.Migrate();
            StoredProcedureInitializer.EnsureStoredProcedures(connectionString, app.Logger);
        }
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning("Chưa thể tự động khởi tạo CSDL/Stored Procedures khi khởi động (kiểm tra SQL Server hoặc chạy MocGardenDb.sql): {Msg}", ex.Message);
    }
}

app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Mộc Garden API v1 (Buổi 5)"));

// Bắt buộc gọi UseAuthentication() TRƯỚC UseAuthorization()
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

