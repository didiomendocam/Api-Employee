# Application Layer

The **Application** layer implements the application's use cases using the CQRS (Command Query Responsibility Segregation) pattern with MediatR. This layer orchestrates domain entities and infrastructure services to fulfill business requirements.

## 📁 Structure

```
Application/
├── Employees/              # Employee use cases
│   ├── Create/            # Create employee command
│   ├── Update/            # Update employee command
│   ├── Delete/            # Delete employee command
│   ├── GetAll/            # Get all employees query
│   ├── GetById/           # Get employee by ID query
│   └── Responses/          # Response DTOs
├── Auth/                  # Authentication use cases
│   └── Login/             # Login command
└── IoC/                   # Dependency injection configuration
```

## 🎯 Responsibilities

### Commands (Write Operations)
- **`CreateEmployeeCommand`**: Creates a new employee
- **`UpdateEmployeeCommand`**: Updates an existing employee
- **`DeleteEmployeeCommand`**: Deletes an employee
- **`LoginCommand`**: Authenticates a user and generates JWT token

### Queries (Read Operations)
- **`GetAllEmployeesQuery`**: Retrieves all employees
- **`GetByIdEmployeeQuery`**: Retrieves an employee by ID

### Handlers
Each command/query has a corresponding handler that:
- Validates input using FluentValidation
- Orchestrates domain entities
- Uses infrastructure services (repositories, password hasher, token service)
- Records metrics for observability
- Returns appropriate responses

### DTOs (Data Transfer Objects)
- **`EmployeeResponse`**: Response DTO for employee data
- **`LoginRequest`**: Request DTO for login
- **`LoginResponse`**: Response DTO for login (contains JWT token)
- **`CreateEmployeeRequest`**: Request DTO for creating employee
- **`UpdateEmployeeRequest`**: Request DTO for updating employee

### Validators
- **`CreateEmployeeCommandValidator`**: Validates create employee command
- **`UpdateEmployeeCommandValidator`**: Validates update employee command
- **`LoginCommandValidator`**: Validates login command

## 🔗 Dependencies

### Project References
- **Domain**: Uses domain entities, interfaces, and exceptions

### NuGet Packages
- **MediatR** (12.4.1): Implements CQRS pattern
- **FluentValidation** (11.10.0): Request validation
- **FluentValidation.DependencyInjectionExtensions** (11.10.0): DI integration

## 📦 Key Features

### CQRS Pattern
- **Commands**: Modify state (Create, Update, Delete)
- **Queries**: Read data (GetAll, GetById)
- Clear separation of read and write operations

### Validation
- FluentValidation validators for all commands
- Validation errors return structured error responses
- Business rule validation delegated to domain layer

### Metrics Integration
- All handlers record operation metrics
- Tracks success/failure rates
- Measures operation duration
- Records business metrics (employee operations, authentication attempts)

### Error Handling
- Domain exceptions are caught and handled appropriately
- Validation errors are returned as structured responses
- Metrics are recorded even on failures

## 🏗️ Architecture Principles

1. **CQRS**: Clear separation between commands and queries
2. **MediatR**: Decouples request handling from controllers
3. **DTOs**: Separate request/response models from domain entities
4. **Validation**: Input validation at application layer
5. **Orchestration**: Coordinates domain and infrastructure layers

## 💡 Usage Example

```csharp
// In a controller or service
var command = new CreateEmployeeCommand(
    firstName: "John",
    lastName: "Doe",
    email: "john.doe@example.com",
    document: "12345678901",
    birthDate: DateTime.UtcNow.AddYears(-25),
    role: Role.Employee,
    password: "SecurePassword123",
    phones: new List<string> { "1234567890" }
);

var employeeId = await _mediator.Send(command);
```

## 🔄 Request Flow

1. **Request** → Controller receives HTTP request
2. **Command/Query** → Controller creates command/query object
3. **Validation** → FluentValidation validates the request
4. **Handler** → MediatR routes to appropriate handler
5. **Domain** → Handler uses domain entities and rules
6. **Infrastructure** → Handler uses repositories and services
7. **Response** → Handler returns DTO response
8. **Metrics** → Operation metrics are recorded

## 📝 Notes

- This layer depends only on Domain, not Infrastructure
- Handlers are stateless and thread-safe
- All business logic should be in Domain, not here
- This layer orchestrates but doesn't contain business rules
- Easy to test with mocks of domain interfaces
