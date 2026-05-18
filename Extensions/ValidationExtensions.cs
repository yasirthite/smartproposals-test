using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using SmartProposalsApi.Services;

namespace SmartProposalsApi.Extensions;

public static class ValidationExtensions
{
    public static async Task<IResult> ValidateAndExecuteAsync<T>(this T model, IValidationService validationService, Func<Task<IResult>> action)
    {
        var validation = validationService.ValidateModel(model);
        if (!validation.IsValid)
        {
            return Results.BadRequest(new
            {
                message = "Validation failed",
                errors = validation.Errors,
                timestamp = DateTime.UtcNow
            });
        }

        return await action();
    }

    public static async Task<IResult> ValidateEmailAndExecuteAsync(this string email, IValidationService validationService, Func<Task<IResult>> action)
    {
        if (!validationService.IsValidEmail(email))
        {
            return Results.BadRequest(new
            {
                message = "Invalid email address",
                errors = new[] { "Please provide a valid email address" },
                timestamp = DateTime.UtcNow
            });
        }

        return await action();
    }

    public static async Task<IResult> ValidatePasswordAndExecuteAsync(this string password, IValidationService validationService, Func<Task<IResult>> action)
    {
        var validation = validationService.ValidatePasswordStrength(password);
        if (!validation.IsValid)
        {
            return Results.BadRequest(new
            {
                message = "Invalid password",
                errors = new[] { validation.ErrorMessage },
                timestamp = DateTime.UtcNow
            });
        }

        return await action();
    }

    public static async Task<IResult> ValidateGuidAndExecuteAsync(this string guidString, IValidationService validationService, string parameterName, Func<Task<IResult>> action)
    {
        if (!validationService.IsValidGuid(guidString))
        {
            return Results.BadRequest(new
            {
                message = $"Invalid {parameterName}",
                errors = new[] { $"{parameterName} must be a valid GUID" },
                timestamp = DateTime.UtcNow
            });
        }

        return await action();
    }

    public static async Task<IResult> HandleDatabaseErrors(this Task<IResult> resultTask, ILogger logger)
    {
        try
        {
            return await resultTask;
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
        {
            logger.LogError(ex, "Database update error occurred");
            
            if (ex.InnerException?.Message.Contains("duplicate key") == true)
            {
                return Results.Conflict(new
                {
                    message = "A record with this information already exists",
                    timestamp = DateTime.UtcNow
                });
            }

            return Results.Problem(
                title: "Database Error",
                detail: "A database error occurred while processing your request",
                statusCode: 500
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error occurred");
            return Results.Problem(
                title: "Internal Server Error",
                detail: "An unexpected error occurred while processing your request",
                statusCode: 500
            );
        }
    }

    public static IResult CreateValidationErrorResponse(string message, params string[] errors)
    {
        return Results.BadRequest(new
        {
            message,
            errors,
            timestamp = DateTime.UtcNow
        });
    }

    public static IResult CreateSuccessResponse<T>(T data, string message = "Success", int statusCode = 200)
    {
        var response = new
        {
            message,
            data,
            timestamp = DateTime.UtcNow
        };

        return statusCode switch
        {
            201 => Results.Created("", response),
            _ => Results.Ok(response)
        };
    }
}