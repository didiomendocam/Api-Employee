# Employee Management API

Employee Management API developed with .NET 8, following **Clean Architecture** and **Hexagonal Architecture** principles.

## 🏗️ Architecture

The project follows **Clean Architecture** and **Hexagonal Architecture**, organized in layers:

```
Api-Employee
│
├── Api              # Controllers, Authentication, Swagger, IoC
├── Application      # CQRS, Commands, Queries, Handlers
├── Domain           # Entities, Business Rules, Interfaces
├── Infrastructure   # EF Core, Repositories, Auth, JWT, Observability
└── Tests            # Unit and integration tests
```

### Applied Patterns

- ✅ Clean Architecture
- ✅ Hexagonal Architecture
- ✅ CQRS with MediatR
- ✅ Repository Pattern
- ✅ JWT Authentication
- ✅ Domain-Driven Design (DDD - light approach)
- ✅ FluentValidation
- ✅ Observability (Logging, Metrics, Tracing)

## 🚀 Technologies

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core 8.0
- SQL Server
- MediatR
- FluentValidation
- BCrypt
- JWT (Microsoft Identity)
- Docker & Docker Compose
- Swagger / OpenAPI
- Serilog (Structured Logging)
- Prometheus (Metrics)
- OpenTelemetry (Distributed Tracing)
- Sentry (Error Tracking)
- Polly (Resilience)

## 📋 Prerequisites

### For local development:
- .NET 8 SDK
- SQL Server or LocalDB

### For Docker:
- Docker Desktop
- Docker Compose

## 🐳 Running with Docker (Recommended)

### Start the application

```bash
docker compose up --build
```

The API will be available at:
- **API**: `http://localhost:8080`
- **Swagger**: `http://localhost:8080/swagger`
- **SQL Server**: `localhost:1433`

### Stop the application

```bash
docker compose down
```

### Stop and remove volumes (clean database)

```bash
docker compose down -v
```

## ▶️ Running Locally (without Docker)

### 1. Configure database

Update the connection string in `Api/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=EmployeeDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### 2. Apply migrations

```bash
dotnet ef database update --project Infrastructure/Infrastructure.csproj --startup-project Api/Api.csproj
```

### 3. Run the application

```bash
cd Api
dotnet run
```

The API will be available at:
- **API**: `https://localhost:5001` or `http://localhost:5000`
- **Swagger**: `https://localhost:5001/swagger` or `http://localhost:5000/swagger`

## 🔐 Authentication

### Admin User (Seed Data)

When the application starts, an admin user is automatically created:

```
Email: admin@employee.com
Password: admin@123
Role: Director
```

### Login

```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "admin@employee.com",
  "password": "admin@123"
}
```

**Response:**
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresIn": 3600
}
```

### Using the Token

Add the token in the request header:

```http
Authorization: Bearer {your_token}
```

## 📚 API Endpoints

### Authentication
- `POST /api/auth/login` - Login and get JWT token

### Employees (Requires Authentication)
- `POST /api/employees` - Create employee
- `GET /api/employees` - List all employees
- `GET /api/employees/{id}` - Get employee by ID
- `PUT /api/employees/{id}` - Update employee
- `DELETE /api/employees/{id}` - Delete employee

### Health & Observability
- `GET /health` - Complete health check
- `GET /health/live` - Liveness probe (Kubernetes)
- `GET /health/ready` - Readiness probe (Kubernetes)
- `GET /metrics` - Prometheus metrics

## 🧪 Tests

Run tests with:

```bash
dotnet test
```

Generate coverage report:

```bash
# Windows
.\Tests\generate-coverage-report.ps1

# Linux/Mac
./Tests/generate-coverage-report.sh
```

## 📝 Project Structure

```
Api-Employee/
├── Api/                    # Presentation layer
│   ├── Controllers/        # REST Controllers
│   ├── Middlewares/        # Exception handling, Request logging
│   ├── Dockerfile          # Dockerfile for containerization
│   └── Program.cs          # Application configuration
│
├── Application/            # Application layer
│   ├── Employees/          # Employee features
│   │   ├── Create/         # Command and Handler
│   │   ├── Update/         # Command and Handler
│   │   ├── Delete/         # Command and Handler
│   │   ├── GetAll/         # Query and Handler
│   │   ├── GetById/        # Query and Handler
│   │   └── Responses/       # Response DTOs
│   ├── Auth/               # Authentication features
│   └── IoC/                 # Dependency Injection
│
├── Domain/                 # Domain layer
│   ├── Entities/           # Domain entities
│   ├── Interfaces/         # Contracts (ports)
│   ├── Rules/              # Business rules
│   ├── Enums/              # Enumerations
│   ├── ValueObjects/       # Value objects
│   └── Exceptions/         # Domain exceptions
│
├── Infrastructure/         # Infrastructure layer
│   ├── Persistence/        # EF Core, DbContext, Migrations
│   ├── Repositories/       # Repository implementations
│   ├── Security/           # JWT, BCrypt
│   ├── Auth/               # CurrentUser
│   ├── Resilience/         # Polly policies
│   ├── Observability/      # Metrics, Health Checks
│   └── IoC/                 # Dependency Injection
│
└── Tests/                  # Tests
    ├── Domain/             # Domain tests
    ├── Application/        # Application tests
    └── Infrastructure/     # Infrastructure tests
```

## 🔧 Configuration

### Connection String (Docker)

In `docker-compose.yml`, the connection string is configured for the SQL Server container:

```
Server=sqlserver;Database=EmployeeDb;User Id=sa;Password=StrongPassword!123;TrustServerCertificate=True
```

### JWT Configuration

Configure JWT keys in `Api/appsettings.json`:

```json
{
  "Jwt": {
    "Issuer": "Api-Employee",
    "Audience": "Api-Employee",
    "Key": "YOUR_SECRET_KEY_HERE",
    "ExpirationMinutes": 60
  }
}
```

## 📦 Migrations

### Create new migration

```bash
dotnet ef migrations add MigrationName --project Infrastructure/Infrastructure.csproj --startup-project Api/Api.csproj
```

### Apply migrations

```bash
dotnet ef database update --project Infrastructure/Infrastructure.csproj --startup-project Api/Api.csproj
```

### Revert migration

```bash
dotnet ef migrations remove --project Infrastructure/Infrastructure.csproj --startup-project Api/Api.csproj
```

## 📊 Observability

### Logging
- Structured logging with Serilog
- JSON format logs
- File and console outputs
- Correlation IDs

### Metrics
- Prometheus metrics at `/metrics`
- HTTP request metrics
- Business metrics (employee operations, authentication)
- Database query metrics
- Error metrics

### Tracing
- OpenTelemetry integration
- Jaeger exporter
- Distributed tracing support

### Health Checks
- Database connectivity
- Memory usage
- Disk space
- Application version

## 🚀 Deployment

### Docker
```bash
docker compose up --build
```

### Kubernetes
```bash
kubectl apply -f k8s/
```

See `k8s/README.md` for detailed Kubernetes deployment instructions.

## 📚 Documentation

### Getting Started
- **[Getting Started Guide](GETTING-STARTED.md)** - Step-by-step setup and execution instructions

### Project Documentation
Each project has its own README:
- [Domain README](Domain/README.md)
- [Application README](Application/README.md)
- [Infrastructure README](Infrastructure/README.md)
- [Api README](Api/README.md)
- [Tests README](Tests/README.md)

### Additional Documentation
- [CI/CD Setup](CI-CD-SETUP.md)
- [Observability Implementation](OBSERVABILITY-IMPLEMENTATION.md)
- [Metrics and Observability Roadmap](METRICS-AND-OBSERVABILITY-ROADMAP.md)

## 🎯 Next Steps

- [x] Implement unit tests
- [x] Implement integration tests
- [x] Add structured logging
- [x] Implement observability (metrics, tracing)
- [x] Add health checks
- [x] Implement resilience patterns
- [x] Add CI/CD pipeline
- [ ] Create React frontend
- [ ] Add rate limiting
- [ ] Implement caching

## 📄 License

This project is an example of clean and hexagonal architecture.
