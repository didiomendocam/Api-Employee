using Application.Employees.GetAll;
using Application.Employees.Responses;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Moq;

namespace Tests.Application.Employees.GetAll;

/// <summary>
/// Tests for GetAllEmployeesHandler
/// </summary>
public class GetAllEmployeesHandlerTests
{
    private readonly Mock<IEmployeeRepository> _repositoryMock;
    private readonly Mock<IMetricsService> _metricsMock;
    private readonly GetAllEmployeesHandler _handler;

    public GetAllEmployeesHandlerTests()
    {
        _repositoryMock = new Mock<IEmployeeRepository>();
        _metricsMock = new Mock<IMetricsService>();
        _handler = new GetAllEmployeesHandler(_repositoryMock.Object, _metricsMock.Object);
    }

    [Fact]
    public async Task Handle_Should_Return_All_Employees()
    {
        // Arrange
        var employees = new List<Employee>
        {
            CreateValidEmployee(Guid.NewGuid(), "employee1@example.com"),
            CreateValidEmployee(Guid.NewGuid(), "employee2@example.com"),
            CreateValidEmployee(Guid.NewGuid(), "employee3@example.com")
        };

        _repositoryMock.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(employees);

        var query = new GetAllEmployeesQuery();

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.Count);
        _repositoryMock.Verify(x => x.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Return_Empty_List_When_No_Employees()
    {
        // Arrange
        _repositoryMock.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Employee>());

        var query = new GetAllEmployeesQuery();

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task Handle_Should_Map_All_Employee_Properties()
    {
        // Arrange
        var employeeId = Guid.NewGuid();
        var employee = CreateValidEmployee(employeeId, "test@example.com");
        var phone = Phone.Create("11999999999", employeeId);
        employee.AddPhone(phone);

        _repositoryMock.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Employee> { employee });

        var query = new GetAllEmployeesQuery();

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.Single(result);
        var response = result.First();
        Assert.Equal(employee.Id, response.Id);
        Assert.Equal(employee.FirstName, response.FirstName);
        Assert.Equal(employee.LastName, response.LastName);
        Assert.Equal(employee.Email, response.Email);
        Assert.Equal(employee.Document, response.Document);
        Assert.Equal(employee.Role, response.Role);
        Assert.Single(response.Phones);
        Assert.Equal(employee.CreatedAt, response.CreatedAt);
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
