# Getting Started Guide

This guide will walk you through setting up and running the Employee Management API step by step.

## 📋 Table of Contents

1. [Prerequisites](#prerequisites)
2. [Project Overview](#project-overview)
3. [Setup Options](#setup-options)
4. [Option 1: Running with Docker (Recommended)](#option-1-running-with-docker-recommended)
5. [Option 2: Running Locally](#option-2-running-locally)
6. [Verifying the Setup](#verifying-the-setup)
7. [Accessing the API](#accessing-the-api)
8. [Troubleshooting](#troubleshooting)

## Prerequisites

Before you begin, ensure you have the following installed on your system:

### Required Software

- **.NET 8 SDK** - [Download here](https://dotnet.microsoft.com/download/dotnet/8.0)
  - Verify installation: `dotnet --version` (should show 8.x.x)
- **Docker Desktop** (for Docker option) - [Download here](https://www.docker.com/products/docker-desktop)
  - Verify installation: `docker --version` and `docker compose version`
- **SQL Server** or **SQL Server LocalDB** (for local option only)
  - SQL Server LocalDB comes with Visual Studio
  - Or install [SQL Server Express](https://www.microsoft.com/sql-server/sql-server-downloads)

### Optional Tools

- **Visual Studio 2022** or **Visual Studio Code** - For code editing
- **Postman** or **curl** - For API testing
- **Git** - For version control

## Project Overview

The Employee Management API is a .NET 8 application built with:
- **Clean Architecture** and **Hexagonal Architecture**
- **CQRS** pattern using MediatR
- **Entity Framework Core** for data access
- **SQL Server** database
- **JWT** authentication
- **Swagger/OpenAPI** documentation

### Project Structure

```
Api-Employee/
├── Api/              # REST API layer (entry point)
├── Application/      # Business logic (CQRS handlers)
├── Domain/           # Domain entities and business rules
├── Infrastructure/   # Data access, security, external services
└── Tests/            # Unit and integration tests
```

## Setup Options

You have two options to run the project:

1. **Docker (Recommended)** - Easiest setup, includes database
2. **Local Development** - Requires manual database setup

Choose the option that best fits your needs.

## Option 1: Running with Docker (Recommended)

This is the easiest way to get started. Docker will handle the database and application setup automatically.

### Step 1: Clone the Repository

```bash
git clone <repository-url>
cd Api-Employee
```

### Step 2: Verify Docker is Running

```bash
docker --version
docker compose version
```

Make sure Docker Desktop is running on your machine.

### Step 3: Configure Environment (Optional)

The default configuration in `docker-compose.yml` should work out of the box. If you need to customize:

1. Open `docker-compose.yml`
2. Modify environment variables if needed:
   - Database password
   - API port (default: 8080)
   - SQL Server port (default: 1433)

### Step 4: Build and Start Containers

```bash
docker compose up --build
```

This command will:
- Build the API Docker image
- Start SQL Server container
- Start the API container
- Run database migrations automatically
- Seed initial data (admin user)

**First run may take 2-5 minutes** as it downloads images and builds the application.

### Step 5: Verify Containers are Running

```bash
docker compose ps
```

You should see:
- `api-employee-api-1` - Status: Up
- `api-employee-sqlserver-1` - Status: Up

### Step 6: Check Logs (Optional)

```bash
# View all logs
docker compose logs

# View API logs only
docker compose logs api

# Follow logs in real-time
docker compose logs -f api
```

### Step 7: Access the Application

- **API**: http://localhost:8080
- **Swagger UI**: http://localhost:8080/swagger
- **Health Check**: http://localhost:8080/health
- **Metrics**: http://localhost:8080/metrics

### Stopping the Application

```bash
# Stop containers (keeps data)
docker compose down

# Stop and remove volumes (deletes database)
docker compose down -v
```

### Troubleshooting Docker

**Issue: Port already in use**
```bash
# Change port in docker-compose.yml
ports:
  - "8081:8080"  # Use 8081 instead of 8080
```

**Issue: Container fails to start**
```bash
# Check logs
docker compose logs api

# Rebuild from scratch
docker compose down -v
docker compose up --build
```

## Option 2: Running Locally

This option requires manual database setup but gives you more control.

### Step 1: Clone the Repository

```bash
git clone <repository-url>
cd Api-Employee
```

### Step 2: Install .NET 8 SDK

Download and install from: https://dotnet.microsoft.com/download/dotnet/8.0

Verify installation:
```bash
dotnet --version
# Should output: 8.x.x
```

### Step 3: Set Up SQL Server Database

#### Option A: Using SQL Server LocalDB (Windows)

LocalDB is included with Visual Studio. If you don't have it:

1. Install [SQL Server Express](https://www.microsoft.com/sql-server/sql-server-downloads)
2. Or install [SQL Server LocalDB](https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb)

Verify LocalDB is available:
```bash
sqllocaldb info
```

#### Option B: Using SQL Server Express/Developer

1. Install SQL Server Express or Developer Edition
2. Start SQL Server service
3. Note your server name (usually `localhost` or `(localdb)\MSSQLLocalDB`)

### Step 4: Configure Connection String

1. Open `Api/appsettings.json`
2. Update the connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=EmployeeDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True"
  }
}
```

**For SQL Server Express**, use:
```json
"DefaultConnection": "Server=localhost;Database=EmployeeDb;User Id=sa;Password=YourPassword;TrustServerCertificate=True;MultipleActiveResultSets=True"
```

### Step 5: Restore NuGet Packages

```bash
dotnet restore
```

This downloads all required NuGet packages.

### Step 6: Apply Database Migrations

```bash
dotnet ef database update --project Infrastructure/Infrastructure.csproj --startup-project Api/Api.csproj
```

This will:
- Create the database if it doesn't exist
- Apply all migrations
- Create the schema

### Step 7: Run the Application

```bash
cd Api
dotnet run
```

Or from the root:
```bash
dotnet run --project Api/Api.csproj
```

You should see output like:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
      Now listening on: http://localhost:5000
```

### Step 8: Access the Application

- **API**: https://localhost:5001 or http://localhost:5000
- **Swagger UI**: https://localhost:5001/swagger or http://localhost:5000/swagger
- **Health Check**: https://localhost:5001/health
- **Metrics**: https://localhost:5001/metrics

**Note**: HTTPS uses a development certificate. You may see a security warning - click "Advanced" and "Proceed" to continue.

### Step 9: Seed Initial Data (Automatic)

The application automatically creates an admin user on first run:

- **Email**: `admin@employee.com`
- **Password**: `admin@123`
- **Role**: `Director`

### Troubleshooting Local Setup

**Issue: Cannot connect to database**
```bash
# Verify SQL Server is running
# Windows: Check Services (services.msc)
# Or use: sqllocaldb start MSSQLLocalDB

# Test connection
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "SELECT @@VERSION"
```

**Issue: Migration fails**
```bash
# Remove existing database and recreate
dotnet ef database drop --project Infrastructure/Infrastructure.csproj --startup-project Api/Api.csproj --force
dotnet ef database update --project Infrastructure/Infrastructure.csproj --startup-project Api/Api.csproj
```

**Issue: Port already in use**
```bash
# Change ports in Api/Properties/launchSettings.json
"applicationUrl": "http://localhost:5001;https://localhost:5002"
```

## Verifying the Setup

### 1. Check Health Endpoint

```bash
# Docker
curl http://localhost:8080/health

# Local
curl https://localhost:5001/health
```

Expected response:
```json
{
  "status": "Healthy",
  "totalDuration": "00:00:00.1234567",
  "entries": {
    "database": { "status": "Healthy" },
    "memory": { "status": "Healthy" },
    "disk": { "status": "Healthy" }
  }
}
```

### 2. Access Swagger UI

Open in browser:
- Docker: http://localhost:8080/swagger
- Local: https://localhost:5001/swagger

You should see the API documentation with all available endpoints.

### 3. Test Login Endpoint

Using Swagger UI or curl:

```bash
curl -X POST http://localhost:8080/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@employee.com",
    "password": "admin@123"
  }'
```

Expected response:
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresIn": 3600
}
```

## Accessing the API

### Authentication

1. **Login** to get a JWT token:
   ```http
   POST /api/auth/login
   Content-Type: application/json
   
   {
     "email": "admin@employee.com",
     "password": "admin@123"
   }
   ```

2. **Use the token** in subsequent requests:
   ```http
   Authorization: Bearer {your_token_here}
   ```

### Example: Get All Employees

```bash
curl -X GET http://localhost:8080/api/employees \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

### Example: Create Employee

```bash
curl -X POST http://localhost:8080/api/employees \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "John",
    "lastName": "Doe",
    "email": "john.doe@example.com",
    "document": "12345678901",
    "birthDate": "1990-01-01T00:00:00Z",
    "role": "Employee",
    "password": "SecurePassword123",
    "phones": ["1234567890"]
  }'
```

## Troubleshooting

### Common Issues

#### 1. Database Connection Errors

**Symptoms**: `Cannot open database "EmployeeDb"` or connection timeout

**Solutions**:
- Verify SQL Server is running
- Check connection string in `appsettings.json`
- For Docker: Ensure SQL Server container is up (`docker compose ps`)
- For LocalDB: Start it with `sqllocaldb start MSSQLLocalDB`

#### 2. Migration Errors

**Symptoms**: `Migration failed` or `Table already exists`

**Solutions**:
```bash
# Remove and recreate database
dotnet ef database drop --project Infrastructure --startup-project Api --force
dotnet ef database update --project Infrastructure --startup-project Api
```

#### 3. Port Already in Use

**Symptoms**: `Address already in use` or `Port 8080 is already allocated`

**Solutions**:
- Docker: Change port in `docker-compose.yml`
- Local: Change port in `Api/Properties/launchSettings.json`
- Or stop the process using the port

#### 4. JWT Token Errors

**Symptoms**: `401 Unauthorized` or `Invalid token`

**Solutions**:
- Ensure you're using the token from the login response
- Check token hasn't expired (default: 60 minutes)
- Verify `Authorization: Bearer {token}` header format

#### 5. CORS Errors (Frontend Integration)

**Symptoms**: `CORS policy` errors in browser console

**Solutions**:
- Check CORS configuration in `Api/Program.cs`
- Add your frontend URL to allowed origins
- For development, you can temporarily allow all origins

### Getting Help

1. **Check Logs**:
   - Docker: `docker compose logs api`
   - Local: Check console output or log files in `Api/logs/`

2. **Verify Configuration**:
   - Check `Api/appsettings.json` for correct settings
   - Verify environment variables if using them

3. **Run Tests**:
   ```bash
   dotnet test
   ```
   All tests should pass. If they fail, there may be a configuration issue.

4. **Check Documentation**:
   - See project README files in each layer
   - Review Swagger documentation at `/swagger`

## Next Steps

Once the application is running:

1. **Explore the API** using Swagger UI
2. **Read the Documentation**:
   - [Main README](README.md)
   - [Domain README](Domain/README.md)
   - [Application README](Application/README.md)
   - [Infrastructure README](Infrastructure/README.md)
   - [API README](Api/README.md)
3. **Run Tests**:
   ```bash
   dotnet test
   ```
4. **Check Code Coverage**:
   ```bash
   # Windows
   .\Tests\generate-coverage-report.ps1
   
   # Linux/Mac
   ./Tests/generate-coverage-report.sh
   ```

## Additional Resources

- [.NET Documentation](https://learn.microsoft.com/dotnet/)
- [Entity Framework Core](https://learn.microsoft.com/ef/core/)
- [ASP.NET Core](https://learn.microsoft.com/aspnet/core/)
- [Docker Documentation](https://docs.docker.com/)

---

**Need Help?** Check the troubleshooting section above or review the project documentation files.
