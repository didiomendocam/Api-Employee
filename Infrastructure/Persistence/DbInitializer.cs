using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Persistence;

/// <summary>
/// Database initializer for seeding initial data
/// </summary>
public static class DbInitializer
{
    /// <summary>
    /// Applies migrations and seeds initial data
    /// </summary>
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        // Apply migrations
        await context.Database.MigrateAsync();

        // Check if database already has data
        if (await context.Employees.AnyAsync())
            return;

        // Create admin user (without phones first)
        var adminPasswordHash = passwordHasher.Hash("admin@123");
        
        var admin = Employee.Create(
            firstName: "Master",
            lastName: "Admin",
            email: "admin@employee.com",
            document: "00000000000",
            birthDate: DateTime.UtcNow.AddYears(-30),
            role: Role.Director,
            passwordHash: adminPasswordHash,
            phones: null // Will be added after employee is created
        );

        // Add employee first to get the ID
        await context.Employees.AddAsync(admin);
        await context.SaveChangesAsync();

        // Add phones with correct EmployeeId
        var phone1 = Phone.Create("51999999999", admin.Id);
        var phone2 = Phone.Create("51888888888", admin.Id);
        admin.AddPhone(phone1);
        admin.AddPhone(phone2);

        await context.SaveChangesAsync();
    }
}
