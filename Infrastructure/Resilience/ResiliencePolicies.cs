using Polly;
using Polly.Extensions.Http;
using System.Net;

namespace Infrastructure.Resilience;

/// <summary>
/// Resilience policies for handling transient failures and circuit breaking
/// Following Hexagonal Architecture - Infrastructure layer responsibility
/// </summary>
public static class ResiliencePolicies
{
    /// <summary>
    /// Retry policy for HTTP requests
    /// Retries up to 3 times with exponential backoff
    /// </summary>
    public static IAsyncPolicy<HttpResponseMessage> GetHttpRetryPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .OrResult(msg => msg.StatusCode == HttpStatusCode.TooManyRequests)
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (outcome, timespan, retryCount, context) =>
                {
                    // Log retry attempt (would use ILogger in production)
                    Console.WriteLine($"Retry {retryCount} after {timespan.TotalSeconds}s");
                }
            );
    }

    /// <summary>
    /// Circuit breaker policy for HTTP requests
    /// Opens circuit after 5 consecutive failures
    /// </summary>
    public static IAsyncPolicy<HttpResponseMessage> GetHttpCircuitBreakerPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .CircuitBreakerAsync(
                handledEventsAllowedBeforeBreaking: 5,
                durationOfBreak: TimeSpan.FromSeconds(30),
                onBreak: (result, duration) =>
                {
                    Console.WriteLine($"Circuit breaker opened for {duration.TotalSeconds}s");
                },
                onReset: () =>
                {
                    Console.WriteLine("Circuit breaker reset");
                }
            );
    }

    /// <summary>
    /// Fallback policy for HTTP requests
    /// Returns a default response when all retries fail
    /// </summary>
    public static IAsyncPolicy<HttpResponseMessage> GetHttpFallbackPolicy()
    {
        return Policy<HttpResponseMessage>
            .Handle<HttpRequestException>()
            .OrResult(r => !r.IsSuccessStatusCode)
            .FallbackAsync(
                fallbackAction: async (ct) =>
                {
                    // Return a default response
                    var response = new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
                    {
                        Content = new StringContent("Service temporarily unavailable. Please try again later.")
                    };
                    return await Task.FromResult(response);
                },
                onFallbackAsync: async (result) =>
                {
                    Console.WriteLine("Fallback policy executed");
                    await Task.CompletedTask;
                }
            );
    }

    /// <summary>
    /// Combined policy: Retry -> Circuit Breaker -> Fallback
    /// </summary>
    public static IAsyncPolicy<HttpResponseMessage> GetHttpResiliencePolicy()
    {
        return Policy.WrapAsync(
            GetHttpFallbackPolicy(),
            GetHttpCircuitBreakerPolicy(),
            GetHttpRetryPolicy()
        );
    }

    /// <summary>
    /// Retry policy for database operations
    /// Handles transient SQL Server errors
    /// Note: EF Core already has built-in retry logic configured in DependencyInjection
    /// This is kept for reference but EF Core retry is preferred
    /// </summary>
    public static IAsyncPolicy GetDatabaseRetryPolicy()
    {
        return Policy
            .Handle<Microsoft.Data.SqlClient.SqlException>(ex =>
            {
                // SQL Server transient error numbers
                var transientErrors = new[] { 2, 53, 121, 233, 10053, 10054, 10060, 40197, 40501, 40613 };
                return transientErrors.Contains(ex.Number);
            })
            .Or<TimeoutException>()
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (exception, timespan, retryCount, context) =>
                {
                    Console.WriteLine($"Database retry {retryCount} after {timespan.TotalSeconds}s");
                }
            );
    }
}
