using Application.Employees.Create;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces;
using Moq;

namespace Tests.Application.Employees.Create;

/// <summary>
/// Tests for CreateEmployeeHandler
/// </summary>
public class CreateEmployeeHandlerTests
{
    private readonly Mock<IEmployeeRepository> _repositoryMock;
    private readonly Mock<IPasswordHasher> _passwordHasherMock;
    private readonly Mock<ICurrentUser> _currentUserMock;
    private readonly Mock<IMetricsService> _metricsMock;
    private readonly CreateEmployeeHandler _handler;

    public CreateEmployeeHandlerTests()
    {
        _repositoryMock = new Mock<IEmployeeRepository>();
        _passwordHasherMock = new Mock<IPasswordHasher>();
        _currentUserMock = new Mock<ICurrentUser>();
        _metricsMock = new Mock<IMetricsService>();

        _handler = new CreateEmployeeHandler(
            _repositoryMock.Object,
            _passwordHasherMock.Object,
            _currentUserMock.Object,
            _metricsMock.Object
        );
    }

    [Fact]
    public async Task Handle_Should_Create_Employee_When_Data_Is_Valid()
    {
        // Arrange
        _currentUserMock.Setup(x => x.IsAuthenticated).Returns(true);
        _currentUserMock.Setup(x => x.Role).Returns(Role.Leader);
        _repositoryMock.Setup(x => x.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee?)null);
        _passwordHasherMock.Setup(x => x.Hash(It.IsAny<string>()))
            .Returns("hashed_password_12345678901234567890123456789012");

        var command = new CreateEmployeeCommand(
            FirstName: "João",
            LastName: "Silva",
            Email: "joao@example.com",
            Document: "12345678901",
            BirthDate: DateTime.UtcNow.AddYears(-25),
            Role: Role.Employee,
            Password: "Password123!",
            Phones: new List<string> { "11999999999" }
        );

        _repositoryMock.Setup(x => x.AddAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee emp, CancellationToken ct) => emp);
        _repositoryMock.Setup(x => x.UpdateAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotEqual(Guid.Empty, result);
        _repositoryMock.Verify(x => x.GetByEmailAsync(command.Email, It.IsAny<CancellationToken>()), Times.Once);
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()), Times.Once);
        _passwordHasherMock.Verify(x => x.Hash(command.Password), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Throw_When_Email_Already_Exists()
    {
        // Arrange
        _currentUserMock.Setup(x => x.IsAuthenticated).Returns(true);
        _currentUserMock.Setup(x => x.Role).Returns(Role.Leader);

        var existingEmployee = CreateValidEmployee();
        _repositoryMock.Setup(x => x.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingEmployee);

        var command = new CreateEmployeeCommand(
            FirstName: "João",
            LastName: "Silva",
            Email: "joao@example.com",
            Document: "12345678901",
            BirthDate: DateTime.UtcNow.AddYears(-25),
            Role: Role.Employee,
            Password: "Password123!",
            Phones: null
        );

        // Act & Assert
        var exception = await Assert.ThrowsAsync<DomainException>(() =>
            _handler.Handle(command, CancellationToken.None)
        );

        Assert.Contains("e-mail", exception.Message);
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Throw_When_Role_Hierarchy_Invalid()
    {
        // Arrange
        _currentUserMock.Setup(x => x.IsAuthenticated).Returns(true);
        _currentUserMock.Setup(x => x.Role).Returns(Role.Employee); // Lower role
        _repositoryMock.Setup(x => x.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee?)null);

        var command = new CreateEmployeeCommand(
            FirstName: "João",
            LastName: "Silva",
            Email: "joao@example.com",
            Document: "12345678901",
            BirthDate: DateTime.UtcNow.AddYears(-25),
            Role: Role.Leader, // Higher role - should fail
            Password: "Password123!",
            Phones: null
        );

        // Act & Assert
        await Assert.ThrowsAsync<DomainException>(() =>
            _handler.Handle(command, CancellationToken.None)
        );

        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Create_Employee_Without_Authentication()
    {
        // Arrange
        _currentUserMock.Setup(x => x.IsAuthenticated).Returns(false);
        _repositoryMock.Setup(x => x.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee?)null);
        _passwordHasherMock.Setup(x => x.Hash(It.IsAny<string>()))
            .Returns("hashed_password_12345678901234567890123456789012");

        var command = new CreateEmployeeCommand(
            FirstName: "João",
            LastName: "Silva",
            Email: "joao@example.com",
            Document: "12345678901",
            BirthDate: DateTime.UtcNow.AddYears(-25),
            Role: Role.Employee,
            Password: "Password123!",
            Phones: null
        );

        _repositoryMock.Setup(x => x.AddAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee emp, CancellationToken ct) => emp);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotEqual(Guid.Empty, result);
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Add_Phones_When_Provided()
    {
        // Arrange
        _currentUserMock.Setup(x => x.IsAuthenticated).Returns(true);
        _currentUserMock.Setup(x => x.Role).Returns(Role.Leader);
        _repositoryMock.Setup(x => x.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee?)null);
        _passwordHasherMock.Setup(x => x.Hash(It.IsAny<string>()))
            .Returns("hashed_password_12345678901234567890123456789012");

        var command = new CreateEmployeeCommand(
            FirstName: "João",
            LastName: "Silva",
            Email: "joao@example.com",
            Document: "12345678901",
            BirthDate: DateTime.UtcNow.AddYears(-25),
            Role: Role.Employee,
            Password: "Password123!",
            Phones: new List<string> { "11999999999", "11888888888" }
        );

        Employee? savedEmployee = null;
        _repositoryMock.Setup(x => x.AddAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee emp, CancellationToken ct) =>
            {
                savedEmployee = emp;
                return emp;
            });
        _repositoryMock.Setup(x => x.UpdateAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotEqual(Guid.Empty, result);
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()), Times.Once);
        _repositoryMock.Verify(x => x.UpdateAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    private static Employee CreateValidEmployee()
    {
        var passwordHash = new string('A', 60);
        return Employee.Create(
            firstName: "Existing",
            lastName: "User",
            email: "existing@example.com",
            document: "98765432100",
            birthDate: DateTime.UtcNow.AddYears(-30),
            role: Role.Employee,
            passwordHash: passwordHash
        );
    }
}
