using System.Reflection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Infrastructure.Observability.HealthChecks;

/// <summary>
/// Health check that returns version and build information
/// </summary>
public class VersionHealthCheck : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var assembly = Assembly.GetExecutingAssembly();
            var assemblyName = assembly.GetName();
            var version = assemblyName.Version?.ToString() ?? "Unknown";
            
            var informationalVersion = assembly
                .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
                .InformationalVersion ?? version;

            var buildDate = File.GetLastWriteTime(assembly.Location);

            var data = new Dictionary<string, object>
            {
                ["Version"] = version,
                ["InformationalVersion"] = informationalVersion,
                ["BuildDate"] = buildDate.ToString("O"),
                ["Environment"] = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Unknown",
                ["MachineName"] = Environment.MachineName,
                [".NET Version"] = Environment.Version.ToString()
            };

            return Task.FromResult(HealthCheckResult.Healthy(
                $"Application version {version}",
                data: data
            ));
        }
        catch (Exception ex)
        {
            return Task.FromResult(HealthCheckResult.Unhealthy(
                "Version health check failed",
                ex
            ));
        }
    }
}
