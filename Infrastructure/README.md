# Infrastructure Layer

The **Infrastructure** layer provides implementations for external concerns such as data persistence, security, authentication, observability, and resilience. This layer implements the interfaces defined in the Domain layer.

## 📁 Structure

```
Infrastructure/
├── Persistence/           # Entity Framework Core
│   ├── AppDbContext.cs    # Database context
│   ├── Configurations/    # EF Core entity configurations
│   └── DbInitializer.cs   # Database initialization and seeding
├── Repositories/          # Repository implementations
│   └── EmployeeRepository.cs
├── Security/              # Security services
│   ├── BCryptPasswordHasher.cs
│   └── JwtTokenService.cs
├── Auth/                  # Authentication services
│   └── CurrentUser.cs
├── Resilience/            # Resilience patterns (Polly)
│   └── ResiliencePolicies.cs
├── Observability/         # Observability and metrics
│   ├── Metrics/
│   │   └── ApplicationMetrics.cs
│   └── HealthChecks/
│       ├── MemoryHealthCheck.cs
│       ├── DiskHealthCheck.cs
│       └── VersionHealthCheck.cs
├── Migrations/            # EF Core migrations
└── IoC/                   # Dependency injection configuration
```

## 🎯 Responsibilities

### Data Persistence
- **`AppDbContext`**: Entity Framework Core database context
- **`EmployeeRepository`**: Implements `IEmployeeRepository` using EF Core
- **Entity Configurations**: Fluent API configurations for entities
- **Migrations**: Database schema management

### Security
- **`BCryptPasswordHasher`**: Implements `IPasswordHasher` using BCrypt
- **`JwtTokenService`**: Implements `ITokenService` for JWT generation

### Authentication
- **`CurrentUser`**: Implements `ICurrentUser` to get current authenticated user

### Resilience
- **`ResiliencePolicies`**: Polly policies for:
  - HTTP retry policies
  - Circuit breaker patterns
  - Fallback mechanisms
  - Database retry policies

### Observability
- **`ApplicationMetrics`**: Prometheus metrics implementation
- **Health Checks**:
  - Database connectivity
  - Memory usage
  - Disk space
  - Application version

## 🔗 Dependencies

### Project References
- **Domain**: Implements domain interfaces

### NuGet Packages

#### Data Access
- **Microsoft.EntityFrameworkCore** (8.0.0)
- **Microsoft.EntityFrameworkCore.SqlServer** (8.0.0)
- **Microsoft.EntityFrameworkCore.Design** (8.0.0)

#### Security
- **BCrypt.Net-Next** (4.0.3): Password hashing
- **Microsoft.IdentityModel.Tokens** (8.0.0): JWT tokens
- **System.IdentityModel.Tokens.Jwt** (8.0.0): JWT handling

#### Resilience
- **Polly** (8.4.0): Resilience and fault-handling
- **Polly.Extensions.Http** (3.0.0): HTTP resilience
- **Microsoft.Extensions.Http.Polly** (8.0.0): HTTP client integration

#### Observability
- **prometheus-net** (8.2.1): Prometheus metrics
- **Microsoft.Extensions.Diagnostics.HealthChecks** (8.0.0)
- **Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore** (8.0.0)

#### HTTP
- **Microsoft.AspNetCore.Http** (2.2.0)
- **Microsoft.AspNetCore.Http.Abstractions** (2.2.0)
- **Microsoft.AspNetCore.Authentication.Abstractions** (2.2.0)

## 📦 Key Features

### Database
- SQL Server support via Entity Framework Core
- Automatic retry on transient failures
- Connection pooling
- Migrations support
- Database health checks

### Security
- BCrypt password hashing with salt
- JWT token generation and validation
- Secure password storage

### Resilience
- Automatic retry for transient failures
- Circuit breaker for external services
- Fallback mechanisms
- Configurable retry policies

### Observability
- Prometheus metrics collection
- Database query performance tracking
- Health check endpoints
- Memory and disk monitoring

## 🏗️ Architecture Principles

1. **Interface Implementation**: Implements all Domain interfaces
2. **Dependency Inversion**: Infrastructure depends on Domain abstractions
3. **Separation of Concerns**: Each component has a single responsibility
4. **Testability**: Components can be easily mocked for testing

## 💡 Usage Example

```csharp
// Repository usage
var employee = await _repository.GetByIdAsync(id);
await _repository.AddAsync(newEmployee);

// Password hashing
var hash = _passwordHasher.Hash("password123");
var isValid = _passwordHasher.Verify("password123", hash);

// Token generation
var token = _tokenService.Generate(employee);

// Metrics recording
_metrics.RecordEmployeeOperation("create", "success", duration);
```

## 🔄 Database Configuration

### Connection String
Configured in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=...;Database=EmployeeDb;..."
  }
}
```

### Migrations
```bash
# Create migration
dotnet ef migrations add MigrationName --project Infrastructure --startup-project Api

# Apply migrations
dotnet ef database update --project Infrastructure --startup-project Api
```

## 📝 Notes

- This layer implements Domain interfaces, not the other way around
- All external dependencies are isolated here
- Easy to swap implementations (e.g., change database provider)
- Health checks are registered here but used by API layer
- Metrics are implemented here but interface is in Domain
