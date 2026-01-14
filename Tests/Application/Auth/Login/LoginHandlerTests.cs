using Application.Auth.Login;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Moq;

namespace Tests.Application.Auth.Login;

/// <summary>
/// Tests for LoginHandler
/// </summary>
public class LoginHandlerTests
{
    private readonly Mock<IEmployeeRepository> _repositoryMock;
    private readonly Mock<IPasswordHasher> _passwordHasherMock;
    private readonly Mock<ITokenService> _tokenServiceMock;
    private readonly Mock<IMetricsService> _metricsMock;
    private readonly LoginHandler _handler;

    public LoginHandlerTests()
    {
        _repositoryMock = new Mock<IEmployeeRepository>();
        _passwordHasherMock = new Mock<IPasswordHasher>();
        _tokenServiceMock = new Mock<ITokenService>();
        _metricsMock = new Mock<IMetricsService>();

        _handler = new LoginHandler(
            _repositoryMock.Object,
            _passwordHasherMock.Object,
            _tokenServiceMock.Object,
            _metricsMock.Object
        );
    }

    [Fact]
    public async Task Handle_Should_Return_Token_When_Credentials_Are_Valid()
    {
        // Arrange
        var employee = CreateValidEmployee();
        var expectedToken = "valid_jwt_token_12345";

        _repositoryMock.Setup(x => x.GetByEmailAsync(employee.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(employee);
        _passwordHasherMock.Setup(x => x.Verify("correct_password", employee.PasswordHash))
            .Returns(true);
        _tokenServiceMock.Setup(x => x.Generate(employee))
            .Returns(expectedToken);

        var command = new LoginCommand(employee.Email, "correct_password");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedToken, result.AccessToken);
        Assert.Equal(3600, result.ExpiresIn);
        _repositoryMock.Verify(x => x.GetByEmailAsync(employee.Email, It.IsAny<CancellationToken>()), Times.Once);
        _passwordHasherMock.Verify(x => x.Verify("correct_password", employee.PasswordHash), Times.Once);
        _tokenServiceMock.Verify(x => x.Generate(employee), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Return_Null_When_Employee_Not_Found()
    {
        // Arrange
        _repositoryMock.Setup(x => x.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee?)null);

        var command = new LoginCommand("nonexistent@example.com", "password");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Null(result);
        _passwordHasherMock.Verify(x => x.Verify(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        _tokenServiceMock.Verify(x => x.Generate(It.IsAny<Employee>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Return_Null_When_Password_Is_Invalid()
    {
        // Arrange
        var employee = CreateValidEmployee();

        _repositoryMock.Setup(x => x.GetByEmailAsync(employee.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(employee);
        _passwordHasherMock.Setup(x => x.Verify("wrong_password", employee.PasswordHash))
            .Returns(false);

        var command = new LoginCommand(employee.Email, "wrong_password");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Null(result);
        _passwordHasherMock.Verify(x => x.Verify("wrong_password", employee.PasswordHash), Times.Once);
        _tokenServiceMock.Verify(x => x.Generate(It.IsAny<Employee>()), Times.Never);
    }

    private static Employee CreateValidEmployee()
    {
        var passwordHash = new string('A', 60);
        return Employee.Create(
            firstName: "Test",
            lastName: "User",
            email: "test@example.com",
            document: "12345678901",
            birthDate: DateTime.UtcNow.AddYears(-25),
            role: Role.Employee,
            passwordHash: passwordHash
        );
    }
}
