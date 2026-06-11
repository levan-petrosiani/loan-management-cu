using System.Net;
using System.Text.Json;
using LoanManagement.Application.DTOs.Responses;
using AppExceptions = LoanManagement.Application.Exceptions;

namespace LoanManagement.API.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, message, errors) = ex switch
        {
            AppExceptions.NotFoundException => (HttpStatusCode.NotFound, ex.Message, (Dictionary<string, string[]>?)null),
            AppExceptions.ValidationException ve => (HttpStatusCode.BadRequest, ex.Message, ve.Errors),
            AppExceptions.BusinessRuleException => (HttpStatusCode.UnprocessableEntity, ex.Message, null),
            AppExceptions.DuplicateException => (HttpStatusCode.Conflict, ex.Message, null),
            _ => (HttpStatusCode.InternalServerError, "An unexpected error occurred.", null)
        };

        context.Response.StatusCode = (int)statusCode;

        var response = new ErrorResponse(message, (int)statusCode, errors);
        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}
