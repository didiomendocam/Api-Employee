using System.Diagnostics;
using System.Text;
using Domain.Interfaces;

namespace Api.Middlewares;

/// <summary>
/// Middleware for logging HTTP requests and responses
/// </summary>
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;
    private readonly IMetricsService _metrics;

    public RequestLoggingMiddleware(
        RequestDelegate next,
        ILogger<RequestLoggingMiddleware> logger,
        IMetricsService metrics)
    {
        _next = next;
        _logger = logger;
        _metrics = metrics;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var correlationId = context.Request.Headers["X-Correlation-ID"].FirstOrDefault() 
            ?? Guid.NewGuid().ToString();
        
        context.Items["CorrelationId"] = correlationId;
        context.Response.Headers["X-Correlation-ID"] = correlationId;

        // Log request
        using (_logger.BeginScope(new Dictionary<string, object>
        {
            ["CorrelationId"] = correlationId,
            ["RequestId"] = context.TraceIdentifier,
            ["Method"] = context.Request.Method,
            ["Path"] = context.Request.Path,
            ["QueryString"] = context.Request.QueryString.ToString()
        }))
        {
            _logger.LogInformation(
                "Incoming request: {Method} {Path}{QueryString} from {RemoteIp}",
                context.Request.Method,
                context.Request.Path,
                context.Request.QueryString,
                context.Connection.RemoteIpAddress
            );

            // Increment active requests
            _metrics.IncrementActiveRequests();

            try
            {
                // Capture original response body stream
                var originalBodyStream = context.Response.Body;
                using var responseBody = new MemoryStream();
                context.Response.Body = responseBody;

                await _next(context);

                stopwatch.Stop();
                var duration = stopwatch.Elapsed.TotalSeconds;

                // Record metrics
                var method = context.Request.Method;
                var endpoint = GetEndpoint(context);
                _metrics.RecordHttpRequest(method, endpoint, context.Response.StatusCode, duration);
                _metrics.DecrementActiveRequests();

                // Log response
                responseBody.Seek(0, SeekOrigin.Begin);
                var responseBodyText = await new StreamReader(responseBody).ReadToEndAsync();
                responseBody.Seek(0, SeekOrigin.Begin);

                await responseBody.CopyToAsync(originalBodyStream);

                _logger.LogInformation(
                    "Request completed: {Method} {Path} - Status: {StatusCode} - Duration: {Duration}ms - ResponseSize: {ResponseSize}bytes",
                    method,
                    context.Request.Path,
                    context.Response.StatusCode,
                    stopwatch.ElapsedMilliseconds,
                    responseBody.Length
                );

                // Log slow requests
                if (stopwatch.ElapsedMilliseconds > 1000)
                {
                    _logger.LogWarning(
                        "Slow request detected: {Method} {Path} took {Duration}ms",
                        method,
                        context.Request.Path,
                        stopwatch.ElapsedMilliseconds
                    );
                }

                // Log errors
                if (context.Response.StatusCode >= 400)
                {
                    _metrics.RecordError(
                        context.Response.StatusCode >= 500 ? "server_error" : "client_error",
                        endpoint
                    );

                    _logger.LogWarning(
                        "Request failed: {Method} {Path} - Status: {StatusCode}",
                        method,
                        context.Request.Path,
                        context.Response.StatusCode
                    );
                }
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _metrics.DecrementActiveRequests();
                _metrics.RecordError("exception", GetEndpoint(context));

                _logger.LogError(
                    ex,
                    "Unhandled exception in request: {Method} {Path} - Duration: {Duration}ms",
                    context.Request.Method,
                    context.Request.Path,
                    stopwatch.ElapsedMilliseconds
                );

                throw;
            }
        }
    }

    private static string GetEndpoint(HttpContext context)
    {
        var endpoint = context.Request.Path.Value ?? "/";
        // Normalize endpoint (remove IDs, etc.)
        if (endpoint.StartsWith("/api/employees/") && endpoint.Length > "/api/employees/".Length)
        {
            var parts = endpoint.Split('/');
            if (parts.Length > 3 && Guid.TryParse(parts[3], out _))
            {
                return $"/api/employees/{{id}}";
            }
        }
        return endpoint;
    }
}
