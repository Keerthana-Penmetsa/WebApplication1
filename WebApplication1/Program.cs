using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using WebApplication1;
using WebApplication1.Data;

public partial class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // ✅ Add Controllers & OpenAPI
        builder.Services.AddControllers();
        builder.Services.AddOpenApi();

        // ✅ Database
        builder.Services.AddDbContext<StudentDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

        // ✅ Dependency Injection
        builder.Services.AddScoped<IStudentManager, StudentManager>();

        // ✅ CORS
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowAll",
                p => p.AllowAnyOrigin()
                      .AllowAnyMethod()
                      .AllowAnyHeader());
        });

        // ✅ JWT Authentication
        var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]);

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(key)
                };
            });

        // ✅ Authorization
        builder.Services.AddAuthorization();

        var app = builder.Build();

        // ✅ Development tools
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        // ✅ Middleware Order (VERY IMPORTANT)
        app.UseCors("AllowAll");

        app.UseHttpsRedirection();

        // 🔥 ENABLE THIS (VERY IMPORTANT)
        app.UseAuthentication();   // ✅ MUST come before Authorization
        app.UseAuthorization();

        // ✅ Initialize DB
        var scope = app.Services.CreateScope();
        DbInitializer.Initialize(scope.ServiceProvider.GetRequiredService<StudentDbContext>());

        // ✅ Map Controllers
        app.MapControllers();

        app.Run();
    }
}