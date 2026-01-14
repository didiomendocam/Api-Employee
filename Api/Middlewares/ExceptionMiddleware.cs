using Domain.Exceptions;
using Domain.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Api.Middlewares;

/// <summary>
/// Middleware for handling exceptions globally
/// </summary>
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IMetricsService _metrics;

    public ExceptionMiddleware(
        RequestDelegate next,
        ILogger<ExceptionMiddleware> logger,
        IMetricsService metrics)
    {
        _next = next;
        _logger = logger;
        _metrics = metrics;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (DomainException ex)
        {
            var endpoint = context.Request.Path.Value ?? "/";
            _metrics.RecordError("domain_exception", endpoint);
            
            _logger.LogWarning(
                ex,
                "Business rule violation: {Message}",
                ex.Message
            );

            await HandleDomainExceptionAsync(context, ex);
        }
        catch (ValidationException ex)
        {
            var endpoint = context.Request.Path.Value ?? "/";
            _metrics.RecordError("validation_exception", endpoint);
            
            _logger.LogWarning(
                ex,
                "Validation error: {Errors}",
                string.Join("; ", ex.Errors.Select(e => e.ErrorMessage))
            );

            await HandleValidationExceptionAsync(context, ex);
        }
        catch (Exception ex)
        {
            var endpoint = context.Request.Path.Value ?? "/";
            _metrics.RecordError("unhandled_exception", endpoint);
            
            _logger.LogError(
                ex,
                "Unhandled exception occurred"
            );

            await HandleGenericExceptionAsync(context, ex);
        }
    }

    private static async Task HandleDomainExceptionAsync(HttpContext context, DomainException exception)
    {
        context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
        context.Response.ContentType = "application/json";

        var problemDetails = new ProblemDetails
        {
            Title = "Business rule violation",
            Detail = exception.Message,
            Status = context.Response.StatusCode,
            Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1"
        };

        await context.Response.WriteAsJsonAsync(problemDetails);
    }

    private static async Task HandleValidationExceptionAsync(HttpContext context, ValidationException exception)
    {
        context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
        context.Response.ContentType = "application/json";

        var errors = exception.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.ErrorMessage).ToArray()
            );

        var problemDetails = new ValidationProblemDetails(errors)
        {
            Title = "Validation error",
            Status = context.Response.StatusCode,
            Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1"
        };

        await context.Response.WriteAsJsonAsync(problemDetails);
    }

    private static async Task HandleGenericExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        context.Response.ContentType = "application/json";

        var problemDetails = new ProblemDetails
        {
            Title = "An error occurred while processing your request",
            Detail = context.RequestServices.GetRequiredService<IHostEnvironment>().IsDevelopment()
                ? exception.ToString()
                : "An unexpected error occurred. Please try again later.",
            Status = context.Response.StatusCode,
            Type = "https://tools.ietf.org/html/rfc7231#section-6.6.1"
        };

        await context.Response.WriteAsJsonAsync(problemDetails);
    }
}
