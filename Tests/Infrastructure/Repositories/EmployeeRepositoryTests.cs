using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace Tests.Infrastructure.Repositories;

/// <summary>
/// Tests for EmployeeRepository using In-Memory database
/// </summary>
public class EmployeeRepositoryTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly EmployeeRepository _repository;

    public EmployeeRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        var metricsMock = new Mock<IMetricsService>();
        _repository = new EmployeeRepository(_context, metricsMock.Object);
    }

    [Fact]
    public async Task AddAsync_Should_Add_Employee_To_Database()
    {
        // Arrange
        var employee = CreateValidEmployee();

        // Act
        var result = await _repository.AddAsync(employee, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.NotEqual(Guid.Empty, result.Id);
        var savedEmployee = await _context.Employees.FindAsync(result.Id);
        Assert.NotNull(savedEmployee);
        Assert.Equal(employee.Email, savedEmployee.Email);
    }

    [Fact]
    public async Task GetByIdAsync_Should_Return_Employee_When_Exists()
    {
        // Arrange
        var employee = CreateValidEmployee();
        await _repository.AddAsync(employee, CancellationToken.None);

        // Act
        var result = await _repository.GetByIdAsync(employee.Id, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(employee.Id, result.Id);
        Assert.Equal(employee.Email, result.Email);
    }

    [Fact]
    public async Task GetByIdAsync_Should_Return_Null_When_Not_Exists()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var result = await _repository.GetByIdAsync(nonExistentId, CancellationToken.None);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_Should_Include_Phones()
    {
        // Arrange
        var employee = CreateValidEmployee();
        var phone1 = Phone.Create("11999999999", employee.Id);
        var phone2 = Phone.Create("11888888888", employee.Id);
        employee.AddPhone(phone1);
        employee.AddPhone(phone2);
        await _repository.AddAsync(employee, CancellationToken.None);

        // Act
        var result = await _repository.GetByIdAsync(employee.Id, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Phones.Count);
    }

    [Fact]
    public async Task GetAllAsync_Should_Return_All_Employees()
    {
        // Arrange
        var employee1 = CreateValidEmployee();
        var employee2 = CreateValidEmployee();
        await _repository.AddAsync(employee1, CancellationToken.None);
        await _repository.AddAsync(employee2, CancellationToken.None);

        // Act
        var result = await _repository.GetAllAsync(CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetByEmailAsync_Should_Return_Employee_When_Exists()
    {
        // Arrange
        var employee = CreateValidEmployee();
        await _repository.AddAsync(employee, CancellationToken.None);

        // Act
        var result = await _repository.GetByEmailAsync(employee.Email, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(employee.Email, result.Email);
    }

    [Fact]
    public async Task GetByEmailAsync_Should_Return_Null_When_Not_Exists()
    {
        // Act
        var result = await _repository.GetByEmailAsync("nonexistent@example.com", CancellationToken.None);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateAsync_Should_Update_Employee()
    {
        // Arrange
        var employee = CreateValidEmployee();
        await _repository.AddAsync(employee, CancellationToken.None);

        employee.Update(
            firstName: "Updated",
            lastName: "Name",
            email: "updated@example.com",
            document: "98765432100",
            birthDate: DateTime.UtcNow.AddYears(-30),
            role: Role.Leader
        );

        // Act
        await _repository.UpdateAsync(employee, CancellationToken.None);

        // Assert
        var updated = await _repository.GetByIdAsync(employee.Id, CancellationToken.None);
        Assert.NotNull(updated);
        Assert.Equal("Updated", updated.FirstName);
        Assert.Equal("updated@example.com", updated.Email);
        Assert.NotNull(updated.UpdatedAt);
    }

    [Fact]
    public async Task DeleteAsync_Should_Remove_Employee()
    {
        // Arrange
        var employee = CreateValidEmployee();
        await _repository.AddAsync(employee, CancellationToken.None);

        // Act
        await _repository.DeleteAsync(employee.Id, CancellationToken.None);

        // Assert
        var deleted = await _repository.GetByIdAsync(employee.Id, CancellationToken.None);
        Assert.Null(deleted);
    }

    [Fact]
    public async Task DeleteAsync_Should_Not_Throw_When_Employee_Not_Exists()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act & Assert (should not throw)
        await _repository.DeleteAsync(nonExistentId, CancellationToken.None);
    }

    [Fact]
    public async Task ExistsAsync_Should_Return_True_When_Employee_Exists()
    {
        // Arrange
        var employee = CreateValidEmployee();
        await _repository.AddAsync(employee, CancellationToken.None);

        // Act
        var result = await _repository.ExistsAsync(employee.Id, CancellationToken.None);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task ExistsAsync_Should_Return_False_When_Employee_Not_Exists()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var result = await _repository.ExistsAsync(nonExistentId, CancellationToken.None);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task DeleteAsync_Should_Cascade_Delete_Phones()
    {
        // Arrange
        var employee = CreateValidEmployee();
        var phone = Phone.Create("11999999999", employee.Id);
        employee.AddPhone(phone);
        await _repository.AddAsync(employee, CancellationToken.None);

        // Act
        await _repository.DeleteAsync(employee.Id, CancellationToken.None);

        // Assert
        var phones = await _context.Phones.Where(p => p.EmployeeId == employee.Id).ToListAsync();
        Assert.Empty(phones);
    }

    private static Employee CreateValidEmployee()
    {
        var passwordHash = new string('A', 60);
        // Generate a valid 11-digit CPF document
        var document = new string('1', 11); // 11 digits for CPF
        
        return Employee.Create(
            firstName: "Test",
            lastName: "User",
            email: $"test{Guid.NewGuid()}@example.com", // Unique email
            document: document,
            birthDate: DateTime.UtcNow.AddYears(-25),
            role: Role.Employee,
            passwordHash: passwordHash
        );
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
