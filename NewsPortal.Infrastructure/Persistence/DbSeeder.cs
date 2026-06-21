using Microsoft.EntityFrameworkCore;
using NewsPortal.Domain.Entities;

namespace NewsPortal.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Roles.AnyAsync()) return; // Уже есть данные

        // Роли
        var adminRole = new Role { Name = "Admin" };
        var analystRole = new Role { Name = "Analyst" };
        var operatorRole = new Role { Name = "Operator" };

        db.Roles.AddRange(adminRole, analystRole, operatorRole);
        await db.SaveChangesAsync();

        // Пользователи (пароль: "password" захеширован через BCrypt)
        var users = new List<AppUser>
        {
            new() { UserName = "admin", PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"), RoleId = adminRole.Id },
            new() { UserName = "analyst", PasswordHash = BCrypt.Net.BCrypt.HashPassword("analyst123"), RoleId = analystRole.Id },
            new() { UserName = "operator", PasswordHash = BCrypt.Net.BCrypt.HashPassword("operator123"), RoleId = operatorRole.Id }
        };

        db.Users.AddRange(users);
        await db.SaveChangesAsync();
    }
}