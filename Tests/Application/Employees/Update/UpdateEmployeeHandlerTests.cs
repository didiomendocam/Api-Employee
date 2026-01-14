using Application.Employees.Update;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces;
using Moq;

namespace Tests.Application.Employees.Update;

/// <summary>
/// Tests for UpdateEmployeeHandler
/// </summary>
public class UpdateEmployeeHandlerTests
{
    private readonly Mock<IEmployeeRepository> _repositoryMock;
    private readonly Mock<ICurrentUser> _currentUserMock;
    private readonly Mock<IMetricsService> _metricsMock;
    private readonly UpdateEmployeeHandler _handler;

    public UpdateEmployeeHandlerTests()
    {
        _repositoryMock = new Mock<IEmployeeRepository>();
        _currentUserMock = new Mock<ICurrentUser>();
        _metricsMock = new Mock<IMetricsService>();

        _handler = new UpdateEmployeeHandler(
            _repositoryMock.Object,
            _currentUserMock.Object,
            _metricsMock.Object
        );
    }

    [Fact]
    public async Task Handle_Should_Update_Employee_When_Valid()
    {
        // Arrange
        var employeeId = Guid.NewGuid();
        var existingEmployee = CreateValidEmployee(employeeId, "old@example.com");

        _currentUserMock.Setup(x => x.IsAuthenticated).Returns(true);
        _currentUserMock.Setup(x => x.Role).Returns(Role.Leader);
        _repositoryMock.Setup(x => x.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingEmployee);
        _repositoryMock.Setup(x => x.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee?)null);
        _repositoryMock.Setup(x => x.UpdateAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var command = new UpdateEmployeeCommand(
            Id: employeeId,
            FirstName: "Maria",
            LastName: "Santos",
            Email: "maria@example.com",
            Document: "98765432100",
            BirthDate: DateTime.UtcNow.AddYears(-30),
            Role: Role.Employee,
            Phones: new List<string> { "11999999999" }
        );

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result);
        _repositoryMock.Verify(x => x.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()), Times.Once);
        _repositoryMock.Verify(x => x.UpdateAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Throw_When_Employee_Not_Found()
    {
        // Arrange
        var employeeId = Guid.NewGuid();

        _currentUserMock.Setup(x => x.IsAuthenticated).Returns(true);
        _currentUserMock.Setup(x => x.Role).Returns(Role.Leader);
        _repositoryMock.Setup(x => x.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee?)null);

        var command = new UpdateEmployeeCommand(
            Id: employeeId,
            FirstName: "Maria",
            LastName: "Santos",
            Email: "maria@example.com",
            Document: "98765432100",
            BirthDate: DateTime.UtcNow.AddYears(-30),
            Role: Role.Employee,
            Phones: null
        );

        // Act & Assert
        var exception = await Assert.ThrowsAsync<DomainException>(() =>
            _handler.Handle(command, CancellationToken.None)
        );

        Assert.Contains("não encontrado", exception.Message);
        _repositoryMock.Verify(x => x.UpdateAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Throw_When_Email_Already_In_Use_By_Another_Employee()
    {
        // Arrange
        var employeeId = Guid.NewGuid();
        var existingEmployee = CreateValidEmployee(employeeId, "old@example.com");
        var otherEmployee = CreateValidEmployee(Guid.NewGuid(), "other@example.com");

        _currentUserMock.Setup(x => x.IsAuthenticated).Returns(true);
        _currentUserMock.Setup(x => x.Role).Returns(Role.Leader);
        _repositoryMock.Setup(x => x.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingEmployee);
        _repositoryMock.Setup(x => x.GetByEmailAsync("new@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(otherEmployee); // Email already in use

        var command = new UpdateEmployeeCommand(
            Id: employeeId,
            FirstName: "Maria",
            LastName: "Santos",
            Email: "new@example.com", // Email being changed
            Document: "98765432100",
            BirthDate: DateTime.UtcNow.AddYears(-30),
            Role: Role.Employee,
            Phones: null
        );

        // Act & Assert
        var exception = await Assert.ThrowsAsync<DomainException>(() =>
            _handler.Handle(command, CancellationToken.None)
        );

        Assert.Contains("e-mail", exception.Message);
    }

    [Fact]
    public async Task Handle_Should_Allow_Same_Email_For_Same_Employee()
    {
        // Arrange
        var employeeId = Guid.NewGuid();
        var existingEmployee = CreateValidEmployee(employeeId, "same@example.com");

        _currentUserMock.Setup(x => x.IsAuthenticated).Returns(true);
        _currentUserMock.Setup(x => x.Role).Returns(Role.Leader);
        _repositoryMock.Setup(x => x.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingEmployee);
        _repositoryMock.Setup(x => x.UpdateAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var command = new UpdateEmployeeCommand(
            Id: employeeId,
            FirstName: "Maria",
            LastName: "Santos",
            Email: "same@example.com", // Same email
            Document: "98765432100",
            BirthDate: DateTime.UtcNow.AddYears(-30),
            Role: Role.Employee,
            Phones: null
        );

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result);
        // Should not check email uniqueness when email hasn't changed
        _repositoryMock.Verify(x => x.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Throw_When_Role_Hierarchy_Invalid()
    {
        // Arrange
        var employeeId = Guid.NewGuid();
        var existingEmployee = CreateValidEmployee(employeeId, "test@example.com");

        _currentUserMock.Setup(x => x.IsAuthenticated).Returns(true);
        _currentUserMock.Setup(x => x.Role).Returns(Role.Employee); // Lower role
        _repositoryMock.Setup(x => x.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingEmployee);

        var command = new UpdateEmployeeCommand(
            Id: employeeId,
            FirstName: "Maria",
            LastName: "Santos",
            Email: "test@example.com",
            Document: "98765432100",
            BirthDate: DateTime.UtcNow.AddYears(-30),
            Role: Role.Leader, // Higher role - should fail
            Phones: null
        );

        // Act & Assert
        await Assert.ThrowsAsync<DomainException>(() =>
            _handler.Handle(command, CancellationToken.None)
        );
    }

    private static Employee CreateValidEmployee(Guid id, string email)
    {
        var passwordHash = new string('A', 60);
        var employee = Employee.Create(
            firstName: "Test",
            lastName: "User",
            email: email,
            document: "12345678901",
            birthDate: DateTime.UtcNow.AddYears(-25),
            role: Role.Employee,
            passwordHash: passwordHash
        );

        // Use reflection to set ID for testing
        var idProperty = typeof(Entity).GetProperty("Id", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
        if (idProperty != null)
        {
            idProperty.SetValue(employee, id);
        }

        return employee;
    }
}
