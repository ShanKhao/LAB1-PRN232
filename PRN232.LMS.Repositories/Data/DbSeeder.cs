using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Data;
using PRN232.LMS.Repositories.Entities;

namespace PRN232.LMS.Repositories.Data;

/// <summary>
/// Seeds default users at startup if they don't exist.
/// This ensures BCrypt hashes are generated at runtime (not hardcoded in migrations).
/// </summary>
public static class DbSeeder
{
    public static async Task SeedUsersAsync(LmsDbContext context)
    {
        if (await context.Users.AnyAsync()) return;

        var users = new[]
        {
            new User
            {
                Username     = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Role         = "Admin"
            },
            new User
            {
                Username     = "student",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Student@123"),
                Role         = "Student"
            }
        };

        await context.Users.AddRangeAsync(users);
        await context.SaveChangesAsync();
        Console.WriteLine("[DbSeeder] Default users seeded successfully.");
    }
}
