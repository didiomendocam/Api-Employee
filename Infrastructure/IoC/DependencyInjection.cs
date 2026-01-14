using Domain.Interfaces;
using Infrastructure.Auth;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Infrastructure.Resilience;
using Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Infrastructure.IoC;

/// <summary>
/// Dependency injection configuration for Infrastructure layer
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds Infrastructure services to the service collection
    /// </summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database Context with resilience
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")
                    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found."),
                sqlServerOptions =>
                {
                    sqlServerOptions.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(5),
                        errorNumbersToAdd: null
                    );
                    sqlServerOptions.CommandTimeout(30);
                }
            )
        );

        // Health Checks
        services.AddHealthChecks()
            .AddDbContextCheck<AppDbContext>(
                name: "database",
                failureStatus: HealthStatus.Unhealthy,
                tags: new[] { "db", "sql", "sqlserver" }
            )
            .AddCheck<DatabaseHealthCheck>(
                name: "database_connectivity",
                failureStatus: HealthStatus.Degraded,
                tags: new[] { "db", "connectivity" }
            )
            .AddCheck<Observability.HealthChecks.MemoryHealthCheck>(
                name: "memory",
                failureStatus: HealthStatus.Degraded,
                tags: new[] { "system", "memory" }
            )
            .AddCheck<Observability.HealthChecks.DiskHealthCheck>(
                name: "disk",
                failureStatus: HealthStatus.Degraded,
                tags: new[] { "system", "disk" }
            )
            .AddCheck<Observability.HealthChecks.VersionHealthCheck>(
                name: "version",
                failureStatus: HealthStatus.Healthy,
                tags: new[] { "info" }
            );

        // Repositories
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();

        // Security Services
        services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();
        services.AddScoped<ITokenService, JwtTokenService>();

        // Auth Services
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();

        // HTTP Client with resilience policies
        services.AddHttpClient("ResilientHttpClient")
            .AddPolicyHandler(ResiliencePolicies.GetHttpResiliencePolicy());

        // Metrics Service
        services.AddSingleton<Domain.Interfaces.IMetricsService>(_ => Observability.Metrics.ApplicationMetrics.Instance);

        return services;
    }
}

/// <summary>
/// Health check for database connectivity
/// </summary>
public class DatabaseHealthCheck : IHealthCheck
{
    private readonly AppDbContext _context;

    public DatabaseHealthCheck(AppDbContext context)
    {
        _context = context;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Simple connectivity check
            var canConnect = await _context.Database.CanConnectAsync(cancellationToken);
            
            if (canConnect)
            {
                return HealthCheckResult.Healthy("Database is available");
            }

            return HealthCheckResult.Unhealthy("Database is not available");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Database health check failed", ex);
        }
    }
}
