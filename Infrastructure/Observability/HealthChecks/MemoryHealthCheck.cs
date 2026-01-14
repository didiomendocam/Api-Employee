using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Infrastructure.Observability.HealthChecks;

/// <summary>
/// Health check for memory usage
/// </summary>
public class MemoryHealthCheck : IHealthCheck
{
    private readonly long _maxMemoryBytes;

    public MemoryHealthCheck(long maxMemoryBytes = 500_000_000) // 500MB default
    {
        _maxMemoryBytes = maxMemoryBytes;
    }

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var process = System.Diagnostics.Process.GetCurrentProcess();
            var workingSet = process.WorkingSet64;
            var privateMemory = process.PrivateMemorySize64;

            var data = new Dictionary<string, object>
            {
                ["WorkingSetBytes"] = workingSet,
                ["WorkingSetMB"] = workingSet / 1024.0 / 1024.0,
                ["PrivateMemoryBytes"] = privateMemory,
                ["PrivateMemoryMB"] = privateMemory / 1024.0 / 1024.0,
                ["MaxMemoryBytes"] = _maxMemoryBytes,
                ["MaxMemoryMB"] = _maxMemoryBytes / 1024.0 / 1024.0
            };

            if (workingSet > _maxMemoryBytes)
            {
                return Task.FromResult(HealthCheckResult.Unhealthy(
                    $"Memory usage is high: {workingSet / 1024.0 / 1024.0:F2}MB (max: {_maxMemoryBytes / 1024.0 / 1024.0:F2}MB)",
                    data: data
                ));
            }

            if (workingSet > _maxMemoryBytes * 0.8)
            {
                return Task.FromResult(HealthCheckResult.Degraded(
                    $"Memory usage is elevated: {workingSet / 1024.0 / 1024.0:F2}MB",
                    data: data
                ));
            }

            return Task.FromResult(HealthCheckResult.Healthy(
                $"Memory usage is normal: {workingSet / 1024.0 / 1024.0:F2}MB",
                data: data
            ));
        }
        catch (Exception ex)
        {
            return Task.FromResult(HealthCheckResult.Unhealthy(
                "Memory health check failed",
                ex
            ));
        }
    }
}
