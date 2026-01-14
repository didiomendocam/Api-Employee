# 📊 Implementação de Observabilidade e Métricas

Este documento descreve todas as funcionalidades de observabilidade e métricas implementadas no projeto.

## ✅ Funcionalidades Implementadas

### 1. 📝 Structured Logging (Serilog)

**Implementado:**
- ✅ Serilog configurado com múltiplos sinks
- ✅ Logging estruturado em JSON
- ✅ Enrichers: Environment, MachineName, ThreadId
- ✅ Sinks: Console, File, Seq (configurável)
- ✅ Log levels configuráveis
- ✅ Correlation IDs em todas as requisições

**Configuração:**
- `appsettings.json` - Configuração do Serilog
- Logs em arquivo: `logs/api-YYYYMMDD.log`
- Retenção: 7 dias

**Uso:**
```csharp
_logger.LogInformation("Mensagem com contexto {Property}", value);
```

---

### 2. 📈 Prometheus Metrics

**Implementado:**
- ✅ Métricas HTTP (requests, duration, active)
- ✅ Métricas de negócio (employee operations, authentication)
- ✅ Métricas de database (queries, duration)
- ✅ Métricas de erro
- ✅ Métricas de performance (memory)

**Endpoints:**
- `/metrics` - Endpoint Prometheus

**Métricas Disponíveis:**
- `http_requests_total` - Total de requisições HTTP
- `http_request_duration_seconds` - Duração das requisições
- `http_active_requests` - Requisições ativas
- `employee_operations_total` - Operações de employees
- `authentication_attempts_total` - Tentativas de autenticação
- `employees_by_role` - Employees por role
- `database_queries_total` - Total de queries
- `database_query_duration_seconds` - Duração de queries
- `errors_total` - Total de erros
- `memory_usage_bytes` - Uso de memória

---

### 3. 🔍 Request/Response Logging Middleware

**Implementado:**
- ✅ Logging automático de todas as requisições
- ✅ Correlation IDs
- ✅ Logging de requisições lentas (> 1s)
- ✅ Logging de erros (4xx, 5xx)
- ✅ Métricas de request/response

**Informações Logadas:**
- Method, Path, QueryString
- Status Code
- Duration
- Response Size
- Remote IP
- Correlation ID

---

### 4. 🎯 Health Checks Avançados

**Implementado:**
- ✅ Database Health Check
- ✅ Memory Health Check
- ✅ Disk Health Check
- ✅ Version Health Check

**Endpoints:**
- `/health` - Health check completo
- `/health/live` - Liveness probe (Kubernetes)
- `/health/ready` - Readiness probe (Kubernetes)

**Health Checks:**
- `database` - Conectividade do banco
- `database_connectivity` - Verificação de conectividade
- `memory` - Uso de memória (threshold: 500MB)
- `disk` - Espaço em disco (threshold: 20%)
- `version` - Informações de versão

---

### 5. 📊 Distributed Tracing (OpenTelemetry)

**Implementado:**
- ✅ OpenTelemetry configurado
- ✅ Instrumentação automática: ASP.NET Core, HTTP, EF Core
- ✅ Exporters: Console, Jaeger
- ✅ Trace propagation

**Configuração:**
- Jaeger Host/Port configurável via `appsettings.json`
- Service name: `api-employee`
- Service version: `1.0.0`

**Exporters:**
- Console (desenvolvimento)
- Jaeger (produção)

---

### 6. 🚨 Error Tracking (Sentry)

**Implementado:**
- ✅ Sentry configurado (opcional)
- ✅ Error tracking automático
- ✅ Performance monitoring
- ✅ Release tracking

**Configuração:**
- DSN configurável via `appsettings.json`
- Traces sample rate: 100%
- Profiles sample rate: 100%

---

### 7. 📊 Métricas Customizadas de Negócio

**Implementado:**
- ✅ Employee operations (create, update, delete, get)
- ✅ Authentication attempts (success, failed)
- ✅ Employees by role distribution
- ✅ Database query performance
- ✅ Error tracking por tipo

**Arquitetura:**
- Interface `IMetricsService` no Domain
- Implementação `ApplicationMetrics` na Infrastructure
- Injeção via DI

---

## 🏗️ Arquitetura

### Separação de Responsabilidades

```
Domain/
  └── Interfaces/
      └── IMetricsService.cs  ✅ Interface (contrato)

Infrastructure/
  └── Observability/
      ├── Metrics/
      │   └── ApplicationMetrics.cs  ✅ Implementação Prometheus
      └── HealthChecks/
          ├── MemoryHealthCheck.cs
          ├── DiskHealthCheck.cs
          └── VersionHealthCheck.cs

Api/
  └── Middlewares/
      ├── RequestLoggingMiddleware.cs  ✅ Logging + Métricas
      └── ExceptionMiddleware.cs  ✅ Error tracking + Métricas
```

---

## 📋 Endpoints Disponíveis

### Health Checks
- `GET /health` - Health check completo
- `GET /health/live` - Liveness probe
- `GET /health/ready` - Readiness probe

### Métricas
- `GET /metrics` - Métricas Prometheus

### Logs
- Console (desenvolvimento)
- File: `logs/api-YYYYMMDD.log`
- Seq (se configurado)

---

## 🔧 Configuração

### appsettings.json

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information"
    },
    "WriteTo": [
      { "Name": "Console" },
      { "Name": "File", "Args": { "path": "logs/api-.log" } }
    ]
  },
  "Jaeger": {
    "Host": "localhost",
    "Port": "6831"
  },
  "Sentry": {
    "Dsn": "",
    "Environment": "Development"
  }
}
```

---

## 📊 Exemplo de Uso

### Métricas em Handlers

```csharp
public class CreateEmployeeHandler : IRequestHandler<CreateEmployeeCommand, Guid>
{
    private readonly IMetricsService _metrics;
    
    public async Task<Guid> Handle(...)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            // ... lógica ...
            _metrics.RecordEmployeeOperation("create", "success", stopwatch.Elapsed.TotalSeconds);
            return result;
        }
        catch
        {
            _metrics.RecordEmployeeOperation("create", "failed", stopwatch.Elapsed.TotalSeconds);
            throw;
        }
    }
}
```

### Logging Estruturado

```csharp
_logger.LogInformation(
    "Employee created: {EmployeeId} by {UserId}",
    employeeId,
    userId
);
```

---

## 🚀 Próximos Passos (Opcional)

### Fase 2: Dashboards
- [ ] Grafana dashboards
- [ ] Alertas configurados
- [ ] Visualizações customizadas

### Fase 3: Avançado
- [ ] APM Tool completo
- [ ] Business Metrics Dashboard
- [ ] Security Metrics Dashboard

---

## 📚 Referências

- [Serilog](https://serilog.net/)
- [Prometheus .NET](https://github.com/prometheus-net/prometheus-net)
- [OpenTelemetry](https://opentelemetry.io/)
- [Sentry](https://sentry.io/)

---

**Status:** ✅ **Todas as funcionalidades de alta prioridade implementadas!**
