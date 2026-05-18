using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace SmartProposalsApi.Middleware;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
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
            _logger.LogError(ex, "An unhandled exception occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = new ErrorResponse();

        switch (exception)
        {
            case ArgumentNullException:
                response.StatusCode = (int)HttpStatusCode.BadRequest;
                response.Message = "Required parameter is missing";
                response.Details = exception.Message;
                break;

            case ArgumentException:
                response.StatusCode = (int)HttpStatusCode.BadRequest;
                response.Message = "Invalid argument provided";
                response.Details = exception.Message;
                break;

            case UnauthorizedAccessException:
                response.StatusCode = (int)HttpStatusCode.Unauthorized;
                response.Message = "Unauthorized access";
                response.Details = "You are not authorized to access this resource";
                break;

            case DbUpdateException dbEx:
                response.StatusCode = (int)HttpStatusCode.Conflict;
                response.Message = "Database operation failed";
                
                if (dbEx.InnerException?.Message.Contains("duplicate key") == true)
                {
                    response.Details = "A record with this information already exists";
                }
                else if (dbEx.InnerException?.Message.Contains("foreign key") == true)
                {
                    response.Details = "Referenced record does not exist";
                }
                else
                {
                    response.Details = "A database constraint was violated";
                }
                break;

            case TimeoutException:
                response.StatusCode = (int)HttpStatusCode.RequestTimeout;
                response.Message = "Request timeout";
                response.Details = "The request took too long to process";
                break;

            case FileNotFoundException:
                response.StatusCode = (int)HttpStatusCode.NotFound;
                response.Message = "Resource not found";
                response.Details = exception.Message;
                break;

            case InvalidOperationException when exception.Message.Contains("already exists"):
                response.StatusCode = (int)HttpStatusCode.Conflict;
                response.Message = "Resource already exists";
                response.Details = exception.Message;
                break;

            case InvalidOperationException:
                response.StatusCode = (int)HttpStatusCode.BadRequest;
                response.Message = "Invalid operation";
                response.Details = exception.Message;
                break;

            case NotSupportedException:
                response.StatusCode = (int)HttpStatusCode.NotImplemented;
                response.Message = "Operation not supported";
                response.Details = exception.Message;
                break;

            case FormatException:
                response.StatusCode = (int)HttpStatusCode.BadRequest;
                response.Message = "Invalid format";
                response.Details = "The provided data format is invalid";
                break;

            default:
                response.StatusCode = (int)HttpStatusCode.InternalServerError;
                response.Message = "An unexpected error occurred";
                response.Details = "Please try again later or contact support if the problem persists";
                break;
        }

        context.Response.StatusCode = response.StatusCode;

        var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(jsonResponse);
    }
}

public class ErrorResponse
{
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string? TraceId { get; set; }
}