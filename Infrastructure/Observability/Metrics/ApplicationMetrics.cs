using Domain.Interfaces;
using Prometheus;

namespace Infrastructure.Observability.Metrics;

/// <summary>
/// Application metrics using Prometheus
/// Following Hexagonal Architecture - Infrastructure layer responsibility
/// </summary>
public class ApplicationMetrics : IMetricsService
{
    private static ApplicationMetrics? _instance;
    public static ApplicationMetrics Instance => _instance ??= new ApplicationMetrics();

    private ApplicationMetrics() { }

    // HTTP Metrics
    private static readonly Counter HttpRequestsTotal = Prometheus.Metrics
        .CreateCounter("http_requests_total", "Total number of HTTP requests", new[] { "method", "endpoint", "status" });

    private static readonly Histogram HttpRequestDuration = Prometheus.Metrics
        .CreateHistogram("http_request_duration_seconds", "HTTP request duration in seconds", new[] { "method", "endpoint" });

    private static readonly Gauge ActiveRequests = Prometheus.Metrics
        .CreateGauge("http_active_requests", "Number of active HTTP requests");

    // Business Metrics
    private static readonly Counter EmployeeOperationsTotal = Prometheus.Metrics
        .CreateCounter("employee_operations_total", "Total number of employee operations", new[] { "operation", "status" });

    private static readonly Counter AuthenticationAttemptsTotal = Prometheus.Metrics
        .CreateCounter("authentication_attempts_total", "Total number of authentication attempts", new[] { "status" });

    private static readonly Gauge EmployeesByRole = Prometheus.Metrics
        .CreateGauge("employees_by_role", "Number of employees by role", new[] { "role" });

    private static readonly Histogram EmployeeOperationDuration = Prometheus.Metrics
        .CreateHistogram("employee_operation_duration_seconds", "Employee operation duration in seconds", new[] { "operation" });

    // Database Metrics
    private static readonly Counter DatabaseQueriesTotal = Prometheus.Metrics
        .CreateCounter("database_queries_total", "Total number of database queries", new[] { "operation" });

    private static readonly Histogram DatabaseQueryDuration = Prometheus.Metrics
        .CreateHistogram("database_query_duration_seconds", "Database query duration in seconds", new[] { "operation" });

    // Error Metrics
    private static readonly Counter ErrorsTotal = Prometheus.Metrics
        .CreateCounter("errors_total", "Total number of errors", new[] { "type", "endpoint" });

    // Performance Metrics
    private static readonly Gauge MemoryUsageBytes = Prometheus.Metrics
        .CreateGauge("memory_usage_bytes", "Memory usage in bytes", new[] { "type" });

    // Public methods for recording metrics
    public void RecordHttpRequest(string method, string endpoint, int statusCode, double duration)
    {
        HttpRequestsTotal.WithLabels(method, endpoint, statusCode.ToString()).Inc();
        HttpRequestDuration.WithLabels(method, endpoint).Observe(duration);
    }

    public void IncrementActiveRequests() => ActiveRequests.Inc();
    public void DecrementActiveRequests() => ActiveRequests.Dec();

    public void RecordEmployeeOperation(string operation, string status, double duration)
    {
        EmployeeOperationsTotal.WithLabels(operation, status).Inc();
        EmployeeOperationDuration.WithLabels(operation).Observe(duration);
    }

    public void RecordAuthenticationAttempt(string status)
    {
        AuthenticationAttemptsTotal.WithLabels(status).Inc();
    }

    public void SetEmployeesByRole(string role, double count)
    {
        EmployeesByRole.WithLabels(role).Set(count);
    }

    public void RecordDatabaseQuery(string operation, double duration)
    {
        DatabaseQueriesTotal.WithLabels(operation).Inc();
        DatabaseQueryDuration.WithLabels(operation).Observe(duration);
    }

    public void RecordError(string type, string endpoint)
    {
        ErrorsTotal.WithLabels(type, endpoint).Inc();
    }

    public void RecordMemoryUsage(string type, long bytes)
    {
        MemoryUsageBytes.WithLabels(type).Set(bytes);
    }
}
