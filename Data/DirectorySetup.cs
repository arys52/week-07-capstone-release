using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using StudentDirectory.Models;

namespace StudentDirectory.Data;

public static class DirectorySetup
{
    public static async Task RunAsync(WebApplication app, string[] args)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (args.Contains("--migrate"))
        {
            var database = new SqliteConnectionStringBuilder(db.Database.GetConnectionString()).DataSource;
            if (database.Length > 0 && database != ":memory:")
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(database))!);
            await db.Database.MigrateAsync();
            Console.WriteLine("Database migrations applied.");
        }

        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        await using var transaction = await db.Database.BeginTransactionAsync();

        await EnsureRolesAsync(roles);
        if (args.Contains("--provision-admin"))
            await CreateAccountAsync(users, app.Configuration, "Admin", "Admin");

        if (args.Contains("--seed-demo"))
        {
            if (!app.Environment.IsDevelopment())
                throw new InvalidOperationException("Demo data is available in Development only.");

            await CreateAccountAsync(users, app.Configuration, "DemoStudent", "Student");
            if (!await db.Students.AnyAsync())
            {
                db.Students.AddRange(new[]
                {
                    Row("Айдана", "Ахметова", "Ақпараттық жүйелер"),
                    Row("Данияр", "Алиев", "Ақпараттық жүйелер"),
                    Row("Нұрсұлтан", "Омаров", "Ақпараттық жүйелер"),
                    Row("Аружан", "Сейітова", "Ақпараттық жүйелер"),
                    Row("Әли", "Төлегенов", "Ақпараттық жүйелер"),
                    Row("Аян", "Абдиров", "Ақпараттық жүйелер"),
                    Row("Мадина", "Қанатова", "Ақпараттық жүйелер"),
                    Row("Жанар", "Мұратова", "Бағдарламалық инженерия"),
                    Row("Ержан", "Дүйсенов", "Бағдарламалық инженерия"),
                    Row("Айбек", "Ермеков", "Математика"),
                    Row("Айсұлу", "Бекова", "Дизайн"),
                    Row("Бекзат", "Сағынов", "Дизайн")
                });
                await db.SaveChangesAsync();
            }
        }

        await transaction.CommitAsync();
        Console.WriteLine("Roles and requested accounts are ready.");
    }

    public static async Task EnsureRolesAtStartupAsync(WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        await EnsureRolesAsync(roles);
    }

    private static async Task EnsureRolesAsync(RoleManager<IdentityRole> roles)
    {
        foreach (var role in new[] { "Admin", "Student" })
        {
            if (!await roles.RoleExistsAsync(role))
            {
                var result = await roles.CreateAsync(new IdentityRole(role));
                if (!result.Succeeded && !await roles.RoleExistsAsync(role))
                    Check(result);
            }
        }
    }

    private static Student Row(string first, string last, string specialty) =>
        new() { FirstName = first, LastName = last, Specialty = specialty };

    private static async Task CreateAccountAsync(UserManager<ApplicationUser> users, IConfiguration config, string section, string role)
    {
        var email = config[$"{section}:Email"] ?? throw new InvalidOperationException($"Set {section}__Email.");
        var password = config[$"{section}:Password"] ?? throw new InvalidOperationException($"Set {section}__Password.");
        var user = await users.FindByEmailAsync(email);
        if (user is not null)
        {
            if (!await users.IsInRoleAsync(user, role))
                throw new InvalidOperationException("The address belongs to an existing account with a different role.");
            return;
        }

        user = new ApplicationUser { Email = email, UserName = email, FirstName = "Демо", LastName = role };
        Check(await users.CreateAsync(user, password));
        Check(await users.AddToRoleAsync(user, role));
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(", ", result.Errors.Select(error => error.Code)));
    }
}
