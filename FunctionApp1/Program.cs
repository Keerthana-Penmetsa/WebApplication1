using Microsoft.AspNetCore.Hosting.Server;
using WebApplication1;
using WebApplication1.Data;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()
    .ConfigureServices(services =>
    {
        // ✅ Add DbContext
        services.AddDbContext<StudentDbContext>(options =>
            options.UseSqlServer("Server=localhost\\\\SQLEXPRESS01;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;"));

        // ✅ Add StudentManager
        services.AddScoped<IStudentManager, StudentManager>();
    })
    .Build();

host.Run();