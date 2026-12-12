
using BLL;
using BLL.Interfaces;
using DAL;
using DAL.Helper;
using DAL.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using QLDD_API;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Đăng ký Controller
builder.Services.AddControllers();

// Đăng ký DatabaseHelper
builder.Services.AddScoped<IDatabaseHelper, DatabaseHelper>();

// Đọc cấu hình JWT
var jwtSettings = builder.Configuration.GetSection("Jwt");

var secretKey = jwtSettings["Key"]
    ?? throw new InvalidOperationException("Chưa cấu hình JWT Key.");

// Cấu hình xác thực JWT
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidIssuer = jwtSettings["Issuer"],

        ValidateAudience = false,
        ValidAudience = jwtSettings["Audience"],

        ValidateLifetime = true,

        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(secretKey)
        ),
        RoleClaimType = ClaimTypes.Role,
        ClockSkew = TimeSpan.Zero

    };
});

// Đăng ký phân quyền
builder.Services.AddAuthorization();

// Cấu hình OpenAPI
builder.Services.AddOpenApi();  
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserBusiness, UserBusiness>();
builder.Services.AddScoped<IChangePasswordRepository, ChangePasswordRepository>();
builder.Services.AddScoped<IChangePasswordBusiness, ChangePasswordBusiness>();
var app = builder.Build();

// Cấu hình HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseHttpsRedirection();

// Xác thực người dùng bằng JWT
app.UseAuthentication();

// Kiểm tra quyền truy cập
app.UseAuthorization();

app.MapControllers();

// API kiểm tra kết nối SQL Server
app.MapGet("/api/test-db", (IDatabaseHelper db) =>
{
    int result = db.ExecuteScalar<int>("SELECT 1");

    return Results.Ok(new
    {
        message = "Kết nối SQL Server thành công!",
        result = result
    });
});

app.Run();
