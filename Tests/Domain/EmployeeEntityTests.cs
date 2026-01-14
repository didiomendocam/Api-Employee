using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;

namespace Tests.Domain;

/// <summary>
/// Tests for Employee entity
/// </summary>
public class EmployeeEntityTests
{
    [Fact]
    public void Create_Should_Create_Employee_With_Valid_Data()
    {
        // Arrange
        var passwordHash = new string('A', 60); // Valid hash length

        // Act
        var employee = Employee.Create(
            firstName: "João",
            lastName: "Silva",
            email: "joao@example.com",
            document: "12345678901",
            birthDate: DateTime.UtcNow.AddYears(-25),
            role: Role.Employee,
            passwordHash: passwordHash
        );

        // Assert
        Assert.NotNull(employee);
        Assert.Equal("João", employee.FirstName);
        Assert.Equal("Silva", employee.LastName);
        Assert.Equal("joao@example.com", employee.Email);
        Assert.Equal(Role.Employee, employee.Role);
        Assert.NotEqual(Guid.Empty, employee.Id);
    }

    [Fact]
    public void Create_Should_Throw_When_Invalid_Data()
    {
        // Arrange
        var passwordHash = new string('A', 60);

        // Act & Assert
        Assert.Throws<DomainException>(() => Employee.Create(
            firstName: "", // Invalid
            lastName: "Silva",
            email: "joao@example.com",
            document: "12345678901",
            birthDate: DateTime.UtcNow.AddYears(-25),
            role: Role.Employee,
            passwordHash: passwordHash
        ));
    }

    [Fact]
    public void AddPhone_Should_Add_Phone_When_Valid()
    {
        // Arrange
        var employee = CreateValidEmployee();
        var phone = Phone.Create("11999999999", employee.Id);

        // Act
        employee.AddPhone(phone);

        // Assert
        Assert.Single(employee.Phones);
        Assert.Equal("11999999999", employee.Phones.First().Number);
    }

    [Fact]
    public void AddPhone_Should_Throw_When_Exceeds_Max_Phones()
    {
        // Arrange
        var employee = CreateValidEmployee();
        var phone1 = Phone.Create("11999999999", employee.Id);
        var phone2 = Phone.Create("11888888888", employee.Id);
        var phone3 = Phone.Create("11777777777", employee.Id);

        employee.AddPhone(phone1);
        employee.AddPhone(phone2);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => employee.AddPhone(phone3));
        Assert.Contains("máximo 2 telefones", exception.Message);
    }

    [Fact]
    public void RemovePhone_Should_Remove_Phone_When_Exists()
    {
        // Arrange
        var employee = CreateValidEmployee();
        var phone = Phone.Create("11999999999", employee.Id);
        employee.AddPhone(phone);
        var phoneId = phone.Id;

        // Act
        employee.RemovePhone(phoneId);

        // Assert
        Assert.Empty(employee.Phones);
    }

    [Fact]
    public void RemovePhone_Should_Throw_When_Phone_Not_Found()
    {
        // Arrange
        var employee = CreateValidEmployee();
        var nonExistentId = Guid.NewGuid();

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => employee.RemovePhone(nonExistentId));
        Assert.Contains("Telefone não encontrado", exception.Message);
    }

    [Fact]
    public void Update_Should_Update_Employee_Data()
    {
        // Arrange
        var employee = CreateValidEmployee();

        // Act
        employee.Update(
            firstName: "Maria",
            lastName: "Santos",
            email: "maria@example.com",
            document: "98765432100",
            birthDate: DateTime.UtcNow.AddYears(-30),
            role: Role.Leader
        );

        // Assert
        Assert.Equal("Maria", employee.FirstName);
        Assert.Equal("Santos", employee.LastName);
        Assert.Equal("maria@example.com", employee.Email);
        Assert.Equal(Role.Leader, employee.Role);
        Assert.NotNull(employee.UpdatedAt);
    }

    [Fact]
    public void UpdatePasswordHash_Should_Update_Password()
    {
        // Arrange
        var employee = CreateValidEmployee();
        var newHash = new string('B', 60);

        // Act
        employee.UpdatePasswordHash(newHash);

        // Assert
        Assert.Equal(newHash, employee.PasswordHash);
        Assert.NotNull(employee.UpdatedAt);
    }

    private static Employee CreateValidEmployee()
    {
        var passwordHash = new string('A', 60);
        return Employee.Create(
            firstName: "João",
            lastName: "Silva",
            email: "joao@example.com",
            document: "12345678901",
            birthDate: DateTime.UtcNow.AddYears(-25),
            role: Role.Employee,
            passwordHash: passwordHash
        );
    }
}
