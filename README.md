# Api-Employee

Employee Management API desenvolvida com .NET 8, seguindo os princípios de **Clean Architecture** e **Arquitetura Hexagonal**.

## 🏗️ Arquitetura

O projeto segue **Clean Architecture** e **Arquitetura Hexagonal**, organizado em camadas:

```
Api-Employee
│
├── Api              # Controllers, Authentication, Swagger, IoC
├── Application      # CQRS, Commands, Queries, Handlers
├── Domain           # Entities, Business Rules, Interfaces
├── Infrastructure   # EF Core, Repositories, Auth, JWT
└── Tests            # Domain and handler tests (a implementar)
```

### Padrões Aplicados

- ✅ Clean Architecture
- ✅ Arquitetura Hexagonal
- ✅ CQRS com MediatR
- ✅ Repository Pattern
- ✅ JWT Authentication
- ✅ Domain-Driven Design (DDD - light approach)
- ✅ FluentValidation

## 🚀 Tecnologias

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

## 📋 Pré-requisitos

### Para desenvolvimento local:
- .NET 8 SDK
- SQL Server ou LocalDB

### Para Docker:
- Docker Desktop
- Docker Compose

## 🐳 Executando com Docker (Recomendado)

### Iniciar a aplicação

```bash
docker compose up --build
```

A API estará disponível em:
- **API**: `http://localhost:8080`
- **Swagger**: `http://localhost:8080` (root)
- **SQL Server**: `localhost:1433`

### Parar a aplicação

```bash
docker compose down
```

### Parar e remover volumes (limpar banco de dados)

```bash
docker compose down -v
```

## ▶️ Executando Localmente (sem Docker)

### 1. Configurar banco de dados

Atualize a connection string em `Api/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=EmployeeDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### 2. Aplicar migrations

```bash
dotnet ef database update --project Infrastructure/Infrastructure.csproj --startup-project Api/Api.csproj
```

### 3. Executar a aplicação

```bash
cd Api
dotnet run
```

A API estará disponível em:
- **API**: `https://localhost:5001` ou `http://localhost:5000`
- **Swagger**: `https://localhost:5001/swagger` ou `http://localhost:5000/swagger`

## 🔐 Autenticação

### Usuário Admin (Seed Data)

Quando a aplicação inicia, um usuário admin é criado automaticamente:

```
Email: admin@employee.com
Senha: admin@123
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

**Resposta:**
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresIn": 3600
}
```

### Usar o Token

Adicione o token no header das requisições:

```http
Authorization: Bearer {seu_token}
```

## 📚 Endpoints da API

### Autenticação
- `POST /api/auth/login` - Login e obtenção de token JWT

### Funcionários (Requer Autenticação)
- `POST /api/employees` - Criar funcionário
- `GET /api/employees` - Listar todos os funcionários
- `GET /api/employees/{id}` - Buscar funcionário por ID
- `PUT /api/employees/{id}` - Atualizar funcionário
- `DELETE /api/employees/{id}` - Deletar funcionário

## 🧪 Testes

Os testes serão implementados na camada `Tests`.

## 📝 Estrutura do Projeto

```
Api-Employee/
├── Api/                    # Camada de apresentação
│   ├── Controllers/        # Controllers REST
│   ├── Middlewares/        # Exception handling
│   ├── Dockerfile          # Dockerfile para containerização
│   └── Program.cs          # Configuração da aplicação
│
├── Application/            # Camada de aplicação
│   ├── Employees/          # Features de funcionários
│   │   ├── Create/         # Command e Handler
│   │   ├── Update/         # Command e Handler
│   │   ├── Delete/         # Command e Handler
│   │   ├── GetAll/         # Query e Handler
│   │   └── GetById/        # Query e Handler
│   ├── Auth/               # Features de autenticação
│   └── IoC/                # Dependency Injection
│
├── Domain/                 # Camada de domínio
│   ├── Entities/           # Entidades de domínio
│   ├── Interfaces/         # Contratos (portas)
│   ├── Rules/              # Regras de negócio
│   ├── Enums/              # Enumerações
│   └── Exceptions/         # Exceções de domínio
│
├── Infrastructure/         # Camada de infraestrutura
│   ├── Persistence/        # EF Core, DbContext, Migrations
│   ├── Repositories/       # Implementações de repositórios
│   ├── Security/           # JWT, BCrypt
│   ├── Auth/               # CurrentUser
│   └── IoC/                # Dependency Injection
│
└── Tests/                  # Testes (a implementar)
```

## 🔧 Configuração

### Connection String (Docker)

No `docker-compose.yml`, a connection string está configurada para o container SQL Server:

```
Server=sqlserver;Database=EmployeeDb;User Id=sa;Password=StrongPassword!123;TrustServerCertificate=True
```

### JWT Configuration

Configure as chaves JWT em `Api/appsettings.json`:

```json
{
  "Jwt": {
    "Issuer": "Api-Employee",
    "Audience": "Api-Employee",
    "Key": "SUA_CHAVE_SECRETA_AQUI",
    "ExpirationMinutes": 60
  }
}
```

## 📦 Migrations

### Criar nova migration

```bash
dotnet ef migrations add NomeDaMigration --project Infrastructure/Infrastructure.csproj --startup-project Api/Api.csproj
```

### Aplicar migrations

```bash
dotnet ef database update --project Infrastructure/Infrastructure.csproj --startup-project Api/Api.csproj
```

### Reverter migration

```bash
dotnet ef migrations remove --project Infrastructure/Infrastructure.csproj --startup-project Api/Api.csproj
```

## 🎯 Próximos Passos

- [ ] Implementar testes unitários
- [ ] Implementar testes de integração
- [ ] Adicionar logging estruturado
- [ ] Implementar cache
- [ ] Adicionar rate limiting
- [ ] Criar frontend React

## 📄 Licença

Este projeto é um exemplo de arquitetura limpa e hexagonal.
