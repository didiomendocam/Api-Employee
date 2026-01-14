# Tests Project

The **Tests** project contains comprehensive unit tests for all layers of the application, ensuring code quality, business rule validation, and proper behavior of components.

## 📁 Structure

```
Tests/
├── Domain/                    # Domain layer tests
│   ├── EmployeeRulesTests.cs
│   ├── PhoneRulesTests.cs
│   └── EmployeeEntityTests.cs
├── Application/              # Application layer tests
│   ├── Auth/
│   │   └── Login/
│   │       └── LoginHandlerTests.cs
│   └── Employees/
│       ├── Create/
│       │   └── CreateEmployeeHandlerTests.cs
│       ├── Update/
│       │   └── UpdateEmployeeHandlerTests.cs
│       ├── Delete/
│       │   └── DeleteEmployeeHandlerTests.cs
│       ├── GetAll/
│       │   └── GetAllEmployeesHandlerTests.cs
│       └── GetById/
│           └── GetByIdEmployeeHandlerTests.cs
├── Infrastructure/            # Infrastructure layer tests
│   ├── Repositories/
│   │   └── EmployeeRepositoryTests.cs
│   └── Security/
│       └── BCryptPasswordHasherTests.cs
└── generate-coverage-report.* # Coverage report scripts
```

## 🎯 Test Coverage

### Domain Tests
- **Business Rules**: Tests for `EmployeeRules` and `PhoneRules`
- **Entity Behavior**: Tests for `Employee` entity methods
- **Validation**: Tests for domain validations

### Application Tests
- **Command Handlers**: Tests for all command handlers
- **Query Handlers**: Tests for all query handlers
- **Validation**: Tests for FluentValidation validators
- **Error Handling**: Tests for exception scenarios

### Infrastructure Tests
- **Repository**: Tests using in-memory database
- **Security**: Tests for password hashing and verification
- **Integration**: Tests for infrastructure components

## 🔗 Dependencies

### Project References
- **Domain**: Tests domain entities and rules
- **Application**: Tests application handlers
- **Infrastructure**: Tests infrastructure implementations

### NuGet Packages

#### Testing Framework
- **xunit** (2.5.3): Testing framework
- **xunit.runner.visualstudio** (2.5.3): Visual Studio test runner
- **Microsoft.NET.Test.Sdk** (17.8.0): Test SDK

#### Mocking
- **Moq** (4.20.72): Mocking framework

#### Code Coverage
- **coverlet.collector** (6.0.0): Code coverage collector
- **coverlet.msbuild** (6.0.0): MSBuild integration
- **ReportGenerator** (5.2.0): HTML coverage reports

#### Database Testing
- **Microsoft.EntityFrameworkCore.InMemory** (8.0.0): In-memory database for testing

## 📦 Key Features

### Unit Tests
- Isolated tests for each component
- Mock dependencies using Moq
- Fast execution
- Clear test names and organization

### Integration Tests
- Repository tests using in-memory database
- Real database interactions
- End-to-end scenarios

### Code Coverage
- Automatic coverage collection
- Multiple output formats (OpenCover, Cobertura, JSON, LCOV)
- HTML reports generation
- Coverage thresholds

## 🏗️ Test Organization

### Naming Convention
- Test class: `{ComponentName}Tests`
- Test method: `{MethodName}_Should_{ExpectedBehavior}_When_{Condition}`

### Test Structure (AAA Pattern)
```csharp
[Fact]
public void CreateEmployee_Should_ReturnEmployeeId_When_ValidData()
{
    // Arrange
    var command = new CreateEmployeeCommand(...);
    
    // Act
    var result = await _handler.Handle(command, CancellationToken.None);
    
    // Assert
    Assert.NotNull(result);
    Assert.NotEqual(Guid.Empty, result);
}
```

## 💡 Running Tests

### Run All Tests
```bash
dotnet test
```

### Run with Coverage
```bash
dotnet test /p:CollectCoverage=true
```

### Generate Coverage Report
```bash
# Windows
.\Tests\generate-coverage-report.ps1

# Linux/Mac
./Tests/generate-coverage-report.sh
```

### Run Specific Test
```bash
dotnet test --filter "FullyQualifiedName~CreateEmployeeHandlerTests"
```

## 📊 Coverage Reports

Coverage reports are generated in:
- `TestResults/coverage.opencover.xml`
- `TestResults/coverage.cobertura.xml`
- `TestResults/coverage.json`
- `TestResults/coverage.info`
- `TestResults/coverage/` (HTML reports)

## ✅ Test Categories

### Domain Tests
- ✅ Business rule validation
- ✅ Entity behavior
- ✅ Value object validation
- ✅ Exception scenarios

### Application Tests
- ✅ Command handlers
- ✅ Query handlers
- ✅ Validation
- ✅ Error handling
- ✅ Metrics recording

### Infrastructure Tests
- ✅ Repository operations
- ✅ Password hashing
- ✅ Database interactions
- ✅ Service implementations

## 📝 Best Practices

1. **Isolation**: Each test is independent
2. **Clarity**: Test names clearly describe what is being tested
3. **Coverage**: Aim for high coverage of business logic
4. **Speed**: Tests run quickly (< 10 seconds total)
5. **Maintainability**: Tests are easy to understand and modify

## 🎯 Current Coverage

- **Domain**: ~72% line coverage
- **Application**: ~35% line coverage
- **Infrastructure**: ~10% line coverage
- **Total**: ~29% line coverage

*Note: Coverage focuses on business logic. Infrastructure and API layers have lower coverage as they are integration points.*
