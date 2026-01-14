# API Layer

The **API** layer is the entry point of the application, providing RESTful endpoints for the React frontend. It handles HTTP requests, authentication, routing, and integrates all layers of the application.

## 📁 Structure

```
Api/
├── Controllers/           # REST API controllers
│   ├── AuthController.cs
│   └── EmployeesController.cs
├── Middlewares/          # Custom middleware
│   ├── ExceptionMiddleware.cs
│   └── RequestLoggingMiddleware.cs
├── Program.cs            # Application entry point and configuration
├── appsettings.json      # Configuration file
├── Dockerfile            # Docker containerization
└── Properties/
    └── launchSettings.json
```

## 🎯 Responsibilities

### Controllers
- **`AuthController`**: Handles authentication endpoints
  - `POST /api/auth/login` - User login
- **`EmployeesController`**: Handles employee CRUD operations
  - `GET /api/employees` - Get all employees
  - `GET /api/employees/{id}` - Get employee by ID
  - `POST /api/employees` - Create employee
  - `PUT /api/employees/{id}` - Update employee
  - `DELETE /api/employees/{id}` - Delete employee

### Middleware
- **`ExceptionMiddleware`**: Global exception handling
  - Catches and formats exceptions
  - Returns structured error responses
  - Records error metrics
- **`RequestLoggingMiddleware`**: Request/response logging
  - Logs all HTTP requests
  - Tracks correlation IDs
  - Records request metrics
  - Detects slow requests

### Configuration
- **`Program.cs`**: Application startup and configuration
  - Service registration
  - Middleware pipeline
  - Authentication/Authorization
  - Swagger/OpenAPI
  - Health checks
  - Observability setup

## 🔗 Dependencies

### Project References
- **Application**: Uses commands/queries via MediatR
- **Domain**: Uses domain entities and exceptions
- **Infrastructure**: Uses infrastructure services

### NuGet Packages

#### Core
- **Microsoft.AspNetCore.OpenApi** (8.0.22)
- **Swashbuckle.AspNetCore** (6.6.2): Swagger/OpenAPI

#### Authentication
- **Microsoft.AspNetCore.Authentication.JwtBearer** (8.0.22)

#### Observability
- **Serilog.AspNetCore** (8.0.0): Structured logging
- **Serilog.Sinks.Console** (5.0.1)
- **Serilog.Sinks.File** (5.0.0)
- **Serilog.Enrichers.Environment** (3.0.1)
- **Serilog.Enrichers.Thread** (4.0.0)
- **Serilog.Sinks.Seq** (6.0.0)
- **prometheus-net.AspNetCore** (8.2.1): Prometheus metrics
- **OpenTelemetry.Extensions.Hosting** (1.7.0)
- **OpenTelemetry.Instrumentation.AspNetCore** (1.8.0)
- **OpenTelemetry.Instrumentation.Http** (1.8.0)
- **OpenTelemetry.Instrumentation.EntityFrameworkCore** (1.0.0-beta.5)
- **OpenTelemetry.Exporter.Console** (1.7.0)
- **OpenTelemetry.Exporter.Jaeger** (1.5.1)
- **Sentry.AspNetCore** (4.3.0): Error tracking

#### CQRS
- **MediatR** (12.4.1)

#### Database
- **Microsoft.EntityFrameworkCore.Design** (8.0.0)

## 📦 Key Features

### RESTful API
- RESTful endpoints following REST conventions
- JSON request/response format
- Proper HTTP status codes
- API versioning ready

### Authentication & Authorization
- JWT Bearer token authentication
- Role-based authorization
- Secure password handling
- Token expiration

### Swagger/OpenAPI
- Interactive API documentation
- JWT authentication support in Swagger UI
- Request/response schemas
- Available at `/swagger`

### CORS
- Configured for React frontend
- Supports multiple origins
- Credentials support

### Observability
- **Structured Logging**: Serilog with JSON format
- **Metrics**: Prometheus metrics endpoint at `/metrics`
- **Tracing**: OpenTelemetry with Jaeger exporter
- **Health Checks**: `/health`, `/health/live`, `/health/ready`
- **Error Tracking**: Sentry integration

### Error Handling
- Global exception handling middleware
- Structured error responses (ProblemDetails)
- Validation error formatting
- Domain exception handling

## 🏗️ Architecture Principles

1. **Thin Controllers**: Controllers only handle HTTP concerns
2. **CQRS**: Uses MediatR to dispatch commands/queries
3. **Separation of Concerns**: Each layer has clear responsibilities
4. **Observability First**: Comprehensive logging, metrics, and tracing

## 💡 API Endpoints

### Authentication
```
POST /api/auth/login
Body: { "email": "user@example.com", "password": "password123" }
Response: { "accessToken": "...", "expiresIn": 3600 }
```

### Employees
```
GET    /api/employees              - Get all employees
GET    /api/employees/{id}          - Get employee by ID
POST   /api/employees               - Create employee
PUT    /api/employees/{id}          - Update employee
DELETE /api/employees/{id}         - Delete employee
```

### Health & Metrics
```
GET /health          - Complete health check
GET /health/live     - Liveness probe
GET /health/ready    - Readiness probe
GET /metrics         - Prometheus metrics
```

## 🔧 Configuration

### appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "..."
  },
  "Jwt": {
    "Issuer": "Api-Employee",
    "Audience": "Api-Employee",
    "Key": "...",
    "ExpirationMinutes": 60
  },
  "Serilog": { ... },
  "Jaeger": { ... },
  "Sentry": { ... }
}
```

## 🚀 Running the API

### Local Development
```bash
dotnet run --project Api
```

### Docker
```bash
docker-compose up
```

### Kubernetes
```bash
kubectl apply -f k8s/
```

## 📝 Notes

- This is the only layer that knows about HTTP
- Controllers are thin and delegate to Application layer
- All business logic is in Domain/Application layers
- Middleware order is important (exception handling early)
- CORS is configured for React frontend integration
