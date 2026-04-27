using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using WebApplication1;
using WebApplication1.Data;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureServices(services =>
    {
        services.AddDbContext<StudentDbContext>(options =>
            options.UseSqlServer("Server=localhost\\SQLEXPRESS01;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;"));

        services.AddScoped<IStudentManager, StudentManager>();
    })
    .Build();

host.Run();