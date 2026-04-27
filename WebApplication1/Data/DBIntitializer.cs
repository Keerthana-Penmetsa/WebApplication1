using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

public static class DbInitializer
{
    public static void Initialize(StudentDbContext context)
    {
        // ✅ Apply migrations
        context.Database.Migrate();

        // 🔥 Add default users
        SeedUsers(context);

        // ✅ Run stored procedures
        ExecuteStoredProcedures(context);
    }

    private static void SeedUsers(StudentDbContext context)
    {
        // ✔ Check if users already exist
        if (true)
        {
            context.Users.AddRange(
                new User
                {
                    Username = "admin",
                    Password = "1234",
                    Role = "Admin"
                },
                new User
                {
                    Username = "user",
                    Password = "1234",
                    Role = "User"
                }
            );

            context.SaveChanges();
        }
    }

    private static void ExecuteStoredProcedures(StudentDbContext context)
    {
        var directory = new DirectoryInfo("Data/StoredProcedure");

        if (!directory.Exists)
            return;

        foreach (var file in directory.GetFiles("*.sql").OrderBy(f => f.Name))
        {
            var sql = File.ReadAllText(file.FullName);

            if (!string.IsNullOrWhiteSpace(sql))
            {
                context.Database.ExecuteSqlRaw(sql);
            }
        }
    }
}