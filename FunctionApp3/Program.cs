using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using WebApplication1;
using WebApplication1.Data;

var builder = FunctionsApplication.CreateBuilder(args);

// ❌ REMOVE THIS LINE
// builder.ConfigureFunctionsWebApplication();

// ✅ DB Connection
builder.Services.AddDbContext<StudentDbContext>(options =>
    options.UseSqlServer(
        "Server=localhost\\SQLEXPRESS01;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;"
    ));

// ✅ Service
builder.Services.AddScoped<IStudentManager, StudentManager>();

builder.Build().Run();