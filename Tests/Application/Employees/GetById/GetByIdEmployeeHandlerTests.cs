using Application.Employees.GetById;
using Application.Employees.Responses;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Moq;

namespace Tests.Application.Employees.GetById;

/// <summary>
/// Tests for GetByIdEmployeeHandler
/// </summary>
public class GetByIdEmployeeHandlerTests
{
    private readonly Mock<IEmployeeRepository> _repositoryMock;
    private readonly Mock<IMetricsService> _metricsMock;
    private readonly GetByIdEmployeeHandler _handler;

    public GetByIdEmployeeHandlerTests()
    {
        _repositoryMock = new Mock<IEmployeeRepository>();
        _metricsMock = new Mock<IMetricsService>();
        _handler = new GetByIdEmployeeHandler(_repositoryMock.Object, _metricsMock.Object);
    }

    [Fact]
    public async Task Handle_Should_Return_Employee_When_Exists()
    {
        // Arrange
        var employeeId = Guid.NewGuid();
        var employee = CreateValidEmployee(employeeId);

        _repositoryMock.Setup(x => x.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(employee);

        var query = new GetByIdEmployeeQuery(employeeId);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(employeeId, result.Id);
        Assert.Equal(employee.FirstName, result.FirstName);
        Assert.Equal(employee.LastName, result.LastName);
        Assert.Equal(employee.Email, result.Email);
        _repositoryMock.Verify(x => x.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Return_Null_When_Employee_Not_Found()
    {
        // Arrange
        var employeeId = Guid.NewGuid();

        _repositoryMock.Setup(x => x.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee?)null);

        var query = new GetByIdEmployeeQuery(employeeId);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.Null(result);
        _repositoryMock.Verify(x => x.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Map_Phones_Correctly()
    {
        // Arrange
        var employeeId = Guid.NewGuid();
        var employee = CreateValidEmployee(employeeId);
        var phone1 = Phone.Create("11999999999", employeeId);
        var phone2 = Phone.Create("11888888888", employeeId);
        employee.AddPhone(phone1);
        employee.AddPhone(phone2);

        _repositoryMock.Setup(x => x.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(employee);

        var query = new GetByIdEmployeeQuery(employeeId);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Phones.Count);
        Assert.Contains("11999999999", result.Phones);
        Assert.Contains("11888888888", result.Phones);
    }

    private static Employee CreateValidEmployee(Guid id)
    {
        var passwordHash = new string('A', 60);
        var employee = Employee.Create(
            firstName: "Test",
            lastName: "User",
            email: "test@example.com",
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
