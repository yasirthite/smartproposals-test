using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using SmartProposalsApi.Services;

namespace SmartProposalsApi.Middleware;

public class ValidationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ValidationMiddleware> _logger;

    public ValidationMiddleware(RequestDelegate next, ILogger<ValidationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, IValidationService validationService)
    {
        try
        {
            // Validate request headers
            var headerValidation = ValidateHeaders(context.Request.Headers);
            if (!headerValidation.IsValid)
            {
                await WriteErrorResponse(context, 400, "Invalid headers", headerValidation.Errors);
                return;
            }

            // Validate content type for POST/PUT requests
            if (context.Request.Method is "POST" or "PUT" or "PATCH")
            {
                var contentTypeValidation = ValidateContentType(context.Request.ContentType);
                if (!contentTypeValidation.IsValid)
                {
                    await WriteErrorResponse(context, 415, "Unsupported Media Type", new List<string> { contentTypeValidation.ErrorMessage });
                    return;
                }
            }

            // Validate request size
            if (context.Request.ContentLength > 1024 * 1024) // 1MB limit
            {
                await WriteErrorResponse(context, 413, "Request too large", new List<string> { "Request body cannot exceed 1MB" });
                return;
            }

            await _next(context);
        }
        catch (ValidationException ex)
        {
            _logger.LogWarning(ex, "Validation error occurred");
            await WriteErrorResponse(context, 400, "Validation error", new List<string> { ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in validation middleware");
            await WriteErrorResponse(context, 500, "Internal server error", new List<string> { "An unexpected error occurred" });
        }
    }

    private static (bool IsValid, List<string> Errors) ValidateHeaders(IHeaderDictionary headers)
    {
        var errors = new List<string>();

        // Check for required headers
        if (!headers.ContainsKey("User-Agent"))
        {
            errors.Add("User-Agent header is required");
        }

        // Validate Authorization header format if present
        if (headers.ContainsKey("Authorization"))
        {
            var authHeader = headers["Authorization"].ToString();
            if (!string.IsNullOrEmpty(authHeader) && !authHeader.StartsWith("Bearer "))
            {
                errors.Add("Invalid Authorization header format");
            }
        }

        // Check for suspicious headers
        var suspiciousHeaders = new[] { "X-Forwarded-Host", "X-Original-Host", "X-Rewrite-Url" };
        foreach (var suspiciousHeader in suspiciousHeaders)
        {
            if (headers.ContainsKey(suspiciousHeader))
            {
                var value = headers[suspiciousHeader].ToString();
                if (!string.IsNullOrEmpty(value) && (value.Contains("javascript:") || value.Contains("<script")))
                {
                    errors.Add($"Suspicious content detected in {suspiciousHeader} header");
                }
            }
        }

        return (errors.Count == 0, errors);
    }

    private static (bool IsValid, string ErrorMessage) ValidateContentType(string? contentType)
    {
        if (string.IsNullOrEmpty(contentType))
        {
            return (false, "Content-Type header is required for POST/PUT/PATCH requests");
        }

        var allowedContentTypes = new[]
        {
            "application/json",
            "application/x-www-form-urlencoded",
            "multipart/form-data"
        };

        var normalizedContentType = contentType.Split(';')[0].Trim().ToLowerInvariant();
        
        if (!allowedContentTypes.Contains(normalizedContentType))
        {
            return (false, $"Content-Type '{normalizedContentType}' is not supported");
        }

        return (true, string.Empty);
    }

    private static async Task WriteErrorResponse(HttpContext context, int statusCode, string message, List<string> errors)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var response = new
        {
            message,
            errors,
            timestamp = DateTime.UtcNow,
            path = context.Request.Path.Value
        };

        var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(jsonResponse);
    }
}