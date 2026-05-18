using System.ComponentModel.DataAnnotations;
using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using SmartProposalsApi.Data;
using SmartProposalsApi.DTOs;
using SmartProposalsApi.Models;
using SmartProposalsApi.Services;
using SmartProposalsApi.Middleware;
using SmartProposalsApi.Extensions;
using smart_proposals_api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using HealthChecks.UI.Client;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddEndpointsApiExplorer();

// Add Health Checks
builder.Services.AddHealthChecks()
    .AddNpgSql(
        connectionString: builder.Configuration.GetConnectionString("DefaultConnection") 
            ?? Environment.GetEnvironmentVariable("NEON_CONNECTION_STRING")
            ?? Environment.GetEnvironmentVariable("DATABASE_URL")
            ?? "Host=ep-solitary-resonance-a1wh-pooler.ap-southeast-1.aws.neon.tech; Database=smart-proposals-dev; Username=; Password=; SSL Mode=VerifyFull; Channel Binding=Require;",
        name: "PostgreSQL Database",
        failureStatus: HealthStatus.Unhealthy,
        tags: new[] { "ready", "db" })
    .AddSendGrid(
        apiKey: builder.Configuration["SendGrid:ApiKey"] ?? "",
        name: "SendGrid Email Service",
        failureStatus: HealthStatus.Degraded,
        tags: new[] { "ready", "email" });

// Add Authentication and Authorization
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    // Use structured JWT configuration only
    var jwtKey = builder.Configuration["Jwt:Key"];
    var issuer = builder.Configuration["Jwt:Issuer"];
    var audience = builder.Configuration["Jwt:Audience"];
    
    if (string.IsNullOrEmpty(jwtKey))
    {
        throw new InvalidOperationException("JWT Key (Jwt:Key) is not configured in appsettings.");
    }
    
    if (string.IsNullOrEmpty(issuer))
    {
        throw new InvalidOperationException("JWT Issuer (Jwt:Issuer) is not configured in appsettings.");
    }
    
    if (string.IsNullOrEmpty(audience))
    {
        throw new InvalidOperationException("JWT Audience (Jwt:Audience) is not configured in appsettings.");
    }
    
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = issuer,
        ValidAudience = audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ClockSkew = TimeSpan.Zero // Remove default 5-minute clock skew
    };
    
    // Add custom event handlers for JWT authentication failures
    options.Events = new JwtBearerEvents
    {
        OnChallenge = context =>
        {
            context.HandleResponse();
            context.Response.StatusCode = 401;
            context.Response.ContentType = "application/json";
            
            var errorMessage = "Authentication required";
            var errorDetails = new List<string>();
            
            if (context.Error == "invalid_token")
            {
                errorMessage = "Invalid token";
                errorDetails.Add("The provided authentication token is invalid or malformed.");
            }
            else if (context.Error == "token_expired" || context.ErrorDescription?.Contains("expired") == true)
            {
                errorMessage = "Token expired";
                errorDetails.Add("Your authentication token has expired. Please log in again.");
            }
            else if (context.Error == "insufficient_scope")
            {
                errorMessage = "Insufficient permissions";
                errorDetails.Add("You do not have the required permissions to access this resource.");
            }
            else if (string.IsNullOrEmpty(context.Request.Headers.Authorization))
            {
                errorMessage = "Missing token";
                errorDetails.Add("Authentication token is required. Please include a valid Bearer token in the Authorization header.");
            }
            else
            {
                errorDetails.Add("Please provide a valid authentication token.");
            }
            
            var response = new ApiErrorResponse(
                Message: errorMessage,
                Errors: errorDetails,
                Timestamp: DateTime.UtcNow
            );
            
            return context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(response, new System.Text.Json.JsonSerializerOptions
            {
                PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
            }));
        },
        OnForbidden = context =>
        {
            context.Response.StatusCode = 403;
            context.Response.ContentType = "application/json";
            
            var response = new ApiErrorResponse(
                Message: "Access forbidden",
                Errors: new List<string> { "You do not have the required role or permissions to access this resource." },
                Timestamp: DateTime.UtcNow
            );
            
            return context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(response, new System.Text.Json.JsonSerializerOptions
            {
                PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
            }));
        }
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole(RoleNames.Admin));
});

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigins", policy =>
    {
        policy.WithOrigins(
            "http://localhost:3000",
            "http://localhost:3001", 
            "http://localhost:5173",
            "https://localhost:5173",
            "https://smartproposals.ai.webengineers.co.in",
            "https://smart-proposals-api.azurewebsites.net",
            "https://*.azurewebsites.net"
        )
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials();
    });
    
    // Add a more permissive policy for Azure Functions
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Add Entity Framework
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? Environment.GetEnvironmentVariable("NEON_CONNECTION_STRING")
    ?? Environment.GetEnvironmentVariable("DATABASE_URL")
    ?? "Host=ep-solitary-resonance-a1whz-pooler.ap-southeast-1.aws.neon.tech; Database=smart-proposals-dev; Username=; Password=; SSL Mode=VerifyFull; Channel Binding=Require;";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

// Add services
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IValidationService, ValidationService>();

// Add request/response logging
builder.Services.AddLogging(config =>
{
    config.AddConsole();
    config.AddDebug();
});

var app = builder.Build();

// Helper method to generate random secure password
static string GenerateRandomPassword()
{
    const string lowercase = "abcdefghijklmnopqrstuvwxyz";
    const string uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    const string digits = "0123456789";
    const string specialChars = "@$!%*?&";
    const string allChars = lowercase + uppercase + digits + specialChars;
    
    var random = new Random();
    var password = new char[12]; // 12 character password
    
    // Ensure at least one character from each required category
    password[0] = lowercase[random.Next(lowercase.Length)];
    password[1] = uppercase[random.Next(uppercase.Length)];
    password[2] = digits[random.Next(digits.Length)];
    password[3] = specialChars[random.Next(specialChars.Length)];
    
    // Fill the rest randomly
    for (int i = 4; i < password.Length; i++)
    {
        password[i] = allChars[random.Next(allChars.Length)];
    }
    
    // Shuffle the password to avoid predictable pattern
    for (int i = password.Length - 1; i > 0; i--)
    {
        int j = random.Next(i + 1);
        (password[i], password[j]) = (password[j], password[i]);
    }
    
    return new string(password);
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseSwagger();
app.UseSwaggerUI();

// Add custom middleware
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<ValidationMiddleware>();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseCors("AllowAll");

// Ensure database is created and migrations are applied
if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();
    }
}

// Health check endpoints (Kubernetes-compliant)
app.MapHealthChecks("/health/live", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = _ => false, // Exclude all health checks for liveness probe
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
})
.WithTags("Health Checks")
.WithSummary("Liveness probe")
.WithDescription("Kubernetes liveness probe - checks if the application is alive")
.WithOpenApi();

app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready"), // Only run checks tagged with 'ready'
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
})
.WithTags("Health Checks")
.WithSummary("Readiness probe")
.WithDescription("Kubernetes readiness probe - checks if the application is ready to handle traffic")
.WithOpenApi();

app.MapHealthChecks("/health", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
})
.WithTags("Health Checks")
.WithSummary("Complete health check")
.WithDescription("Complete health status including all dependencies")
.WithOpenApi();


app.MapPost("/api/auth/login", async (
    LoginRequest request,
    ApplicationDbContext context,
    IJwtService jwtService,
    IValidationService validationService,
    ILogger<Program> logger) =>
{
    try
    {
        // Enhanced validation
        var modelValidation = validationService.ValidateModel(request);
        if (!modelValidation.IsValid)
        {
            return ValidationExtensions.CreateValidationErrorResponse("Login validation failed", modelValidation.Errors.ToArray());
        }

        var customValidation = validationService.ValidateLoginRequest(request.Email, request.Password);
        if (!customValidation.IsValid)
        {
            return ValidationExtensions.CreateValidationErrorResponse("Login validation failed", customValidation.Errors.ToArray());
        }

        // Find user with the given email
        var user = await context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email == request.Email.Trim().ToLowerInvariant());
        
        if (user == null)
        {
            logger.LogWarning("Login attempt with non-existent email: {Email}", request.Email);
            return Results.Json(new ApiErrorResponse(
                Message: "Authentication failed",
                Errors: new List<string> { "Invalid email or password. Please check your credentials and try again." },
                Timestamp: DateTime.UtcNow
            ), statusCode: 401);
        }

        // Check if user is active
        if (!user.IsActive)
        {
            logger.LogWarning("Login attempt with inactive account: {Email}", request.Email);
            return Results.Json(new ApiErrorResponse(
                Message: "Account deactivated",
                Errors: new List<string> { "Your account has been deactivated. Please contact the administrator for assistance." },
                Timestamp: DateTime.UtcNow
            ), statusCode: 401);
        }

        // Verify the password
        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            logger.LogWarning("Invalid password attempt for user: {Email}", request.Email);
            return Results.Json(new ApiErrorResponse(
                Message: "Authentication failed",
                Errors: new List<string> { "Invalid email or password. Please check your credentials and try again." },
                Timestamp: DateTime.UtcNow
            ), statusCode: 401);
        }

        // Generate JWT token
        var token = jwtService.GenerateToken(user);
        var userResponse = new UserResponse(user.Id.ToString(), user.Name, user.Role.Name, user.MustChangePassword);
        var response = new ApiSuccessResponse<LoginResponse>(
            Message: user.MustChangePassword ? "Login successful. You must change your password to continue." : "Login successful",
            Data: new LoginResponse(token, userResponse),
            Timestamp: DateTime.UtcNow
        );

        logger.LogInformation("User logged in successfully: {Email}", user.Email);
        return Results.Ok(response);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error during user login");
        throw;
    }
})
.WithName("Login")
.WithOpenApi()
.WithSummary("User login")
.WithDescription("Authenticates a user and returns a JWT token");

app.MapPost("/api/auth/change-password", async (
    ChangePasswordRequest request,
    ApplicationDbContext context,
    IEmailService emailService,
    IValidationService validationService,
    ClaimsPrincipal claimsPrincipal,
    ILogger<Program> logger) =>
{
    try
    {
        // Get user ID from token
        var userIdString = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdString, out var userId))
        {
            return Results.Json(new ApiErrorResponse(
                Message: "Authorization failed",
                Errors: new List<string> { "Invalid or missing authentication token. Please log in again." },
                Timestamp: DateTime.UtcNow
            ), statusCode: 401);
        }

        // Enhanced validation
        var modelValidation = validationService.ValidateModel(request);
        if (!modelValidation.IsValid)
        {
            return ValidationExtensions.CreateValidationErrorResponse("Change password validation failed", modelValidation.Errors.ToArray());
        }

        var customValidation = validationService.ValidateChangePasswordRequest(request.CurrentPassword, request.NewPassword);
        if (!customValidation.IsValid)
        {
            return ValidationExtensions.CreateValidationErrorResponse("Change password validation failed", customValidation.Errors.ToArray());
        }

        // Find user
        var user = await context.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null)
        {
            logger.LogWarning("Change password attempt for non-existent user: {UserId}", userId);
            return Results.NotFound(new ApiErrorResponse(
                Message: "User not found",
                Errors: new List<string> { "The user account does not exist" },
                Timestamp: DateTime.UtcNow
            ));
        }

        // Verify current password
        if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash))
        {
            logger.LogWarning("Invalid current password for user: {UserId}", userId);
            return Results.BadRequest(new ApiErrorResponse(
                Message: "Invalid current password",
                Errors: new List<string> { "The current password is incorrect" },
                Timestamp: DateTime.UtcNow
            ));
        }

        // Update password and clear the MustChangePassword flag
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        user.MustChangePassword = false;

        await context.SaveChangesAsync();

        // Send password changed notification email
        try
        {
            await emailService.SendPasswordChangedNotificationAsync(user.Email, user.Name);
            logger.LogInformation("Password change notification sent to: {Email}", user.Email);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send password change notification to: {Email}", user.Email);
            // Non-critical error, don't fail the password change
        }

        logger.LogInformation("Password changed successfully for user: {UserId}", userId);
        return Results.Ok(new ApiSuccessResponse<object>(
            Message: "Password changed successfully",
            Data: new { email = user.Email },
            Timestamp: DateTime.UtcNow
        ));
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error during password change");
        throw;
    }
})
.WithName("ChangePassword")
.WithOpenApi()
.WithSummary("Change user password")
.WithDescription("Changes the password for the authenticated user")
.RequireAuthorization();

app.MapPost("/api/auth/forgot-password", async (
    ForgotPasswordRequest request,
    ApplicationDbContext context,
    IEmailService emailService,
    IValidationService validationService,
    ILogger<Program> logger) =>
{
    try
    {
        // Enhanced validation
        var modelValidation = validationService.ValidateModel(request);
        if (!modelValidation.IsValid)
        {
            return ValidationExtensions.CreateValidationErrorResponse("Forgot password validation failed", modelValidation.Errors.ToArray());
        }

        var customValidation = validationService.ValidateForgotPasswordRequest(request.Email);
        if (!customValidation.IsValid)
        {
            return ValidationExtensions.CreateValidationErrorResponse("Forgot password validation failed", customValidation.Errors.ToArray());
        }

        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == request.Email.Trim().ToLowerInvariant());
        if (user == null)
        {
            // Return success even if user doesn't exist (security best practice)
            logger.LogWarning("Forgot password attempt for non-existent email: {Email}", request.Email);
            return Results.Ok(new ApiSuccessResponse<object>(
                Message: "If an account exists with this email, an OTP has been sent",
                Data: new { email = request.Email },
                Timestamp: DateTime.UtcNow
            ));
        }

        var otp = new Random().Next(100000, 999999).ToString();
        user.PasswordResetToken = otp;
        user.ResetTokenExpires = DateTime.UtcNow.AddMinutes(10);

        await context.SaveChangesAsync();

        try
        {
            await emailService.SendPasswordResetEmailAsync(user.Email, user.Name, otp);
            logger.LogInformation("Password reset OTP sent to: {Email}", user.Email);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send password reset email to: {Email}", user.Email);
            return Results.Problem("Failed to send OTP email. Please try again.", statusCode: 500);
        }

        return Results.Ok(new ApiSuccessResponse<object>(
            Message: "OTP has been sent to your email address. It will expire in 10 minutes",
            Data: new { email = request.Email },
            Timestamp: DateTime.UtcNow
        ));
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error during forgot password");
        throw;
    }
})
.WithName("ForgotPassword")
.WithOpenApi()
.WithSummary("Request password reset")
.WithDescription("Sends a password reset OTP to the user's email");

app.MapPost("/api/auth/reset-password", async (
    ResetPasswordRequest request,
    ApplicationDbContext context,
    IEmailService emailService,
    IValidationService validationService,
    ILogger<Program> logger) =>
{
    try
    {
        // Enhanced validation
        var modelValidation = validationService.ValidateModel(request);
        if (!modelValidation.IsValid)
        {
            return ValidationExtensions.CreateValidationErrorResponse("Reset password validation failed", modelValidation.Errors.ToArray());
        }

        var customValidation = validationService.ValidateResetPasswordRequest(request.Email, request.Otp, request.NewPassword);
        if (!customValidation.IsValid)
        {
            return ValidationExtensions.CreateValidationErrorResponse("Reset password validation failed", customValidation.Errors.ToArray());
        }

        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == request.Email.Trim().ToLowerInvariant());
        if (user == null)
        {
            logger.LogWarning("Password reset attempt for non-existent email: {Email}", request.Email);
            return Results.NotFound(new ApiErrorResponse(
                Message: "User with this email does not exist",
                Errors: new List<string> { "No account found with this email address" },
                Timestamp: DateTime.UtcNow
            ));
        }

        if (user.PasswordResetToken != request.Otp || user.ResetTokenExpires < DateTime.UtcNow)
        {
            logger.LogWarning("Invalid or expired OTP for user: {Email}", request.Email);
            return Results.BadRequest(new ApiErrorResponse(
                Message: "Invalid or expired OTP",
                Errors: new List<string> { "The OTP is invalid or has expired. Please contact your administrator for a new invitation" },
                Timestamp: DateTime.UtcNow
            ));
        }

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        user.PasswordResetToken = null;
        user.ResetTokenExpires = null;
        user.MustChangePassword = false; // Clear this flag when password is reset

        await context.SaveChangesAsync();

        // Send password changed notification email
        try
        {
            await emailService.SendPasswordChangedNotificationAsync(user.Email, user.Name);
            logger.LogInformation("Password reset notification sent to: {Email}", user.Email);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send password reset notification to: {Email}", user.Email);
            // Non-critical error, don't fail the password reset
        }

        logger.LogInformation("Password reset successfully for user: {Email}", user.Email);
        return Results.Ok(new ApiSuccessResponse<object>(
            Message: "Password has been reset successfully. You can now log in with your new password",
            Data: new { email = request.Email },
            Timestamp: DateTime.UtcNow
        ));
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error during password reset");
        throw;
    }
})
.WithName("ResetPassword")
.WithOpenApi()
.WithSummary("Reset password with OTP")
.WithDescription("Resets the user's password using the OTP received via email");

// User Management Endpoints (Admin Only)
app.MapGet("/api/users", async (ApplicationDbContext context, int page = 1, int pageSize = 10) =>
{
    var totalUsers = await context.Users.Where(u => u.IsActive).CountAsync();
    var users = await context.Users
        .Include(u => u.Role)
        .Where(u => u.IsActive)
        .OrderBy(u => u.Name)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .Select(u => new { u.Id, u.Name, u.Email, Role = u.Role.Name, u.CreatedAt, u.IsActive })
        .ToListAsync();

    var response = new
    {
        data = users,
        pagination = new
        {
            currentPage = page,
            totalPages = (int)Math.Ceiling(totalUsers / (double)pageSize),
            totalUsers
        }
    };

    return Results.Ok(response);
})
.WithName("ListUsers")
.WithOpenApi()
.WithSummary("List all users")
.WithDescription("Retrieves a paginated list of all users. Admin only.")
.RequireAuthorization("AdminOnly");

app.MapPost("/api/users", async (
    InviteUserRequest request,
    ApplicationDbContext context,
    IEmailService emailService,
    IValidationService validationService,
    ILogger<Program> logger) =>
{
    var modelValidation = validationService.ValidateModel(request);
    if (!modelValidation.IsValid)
    {
        return ValidationExtensions.CreateValidationErrorResponse("Invite validation failed", modelValidation.Errors.ToArray());
    }

    if (await context.Users.AnyAsync(u => u.Email == request.Email))
    {
        return Results.Conflict(new ApiErrorResponse(
            Message: "User with that email already exists",
            Errors: new List<string> { "A user with this email address is already registered" },
            Timestamp: DateTime.UtcNow
        ));
    }

    var role = await context.Roles.FirstOrDefaultAsync(r => r.Name == request.Role);
    if (role == null)
    {
        return Results.BadRequest(new ApiErrorResponse(
            Message: "Invalid role specified",
            Errors: new List<string> { $"Role '{request.Role}' does not exist." },
            Timestamp: DateTime.UtcNow
        ));
    }

    // Generate a random secure password for the new user
    var randomPassword = GenerateRandomPassword();
    
    var user = new User
    {
        Name = request.Name.Trim(),
        Email = request.Email.Trim().ToLowerInvariant(),
        PasswordHash = BCrypt.Net.BCrypt.HashPassword(randomPassword),
        RoleId = role.Id,
        IsActive = true,
        MustChangePassword = true // Force password change on first login
    };

    context.Users.Add(user);
    await context.SaveChangesAsync();

    try
    {
        await emailService.SendWelcomeEmailAsync(user.Email, user.Name, randomPassword);
        logger.LogInformation("Invitation email sent to: {Email}", user.Email);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Failed to send invitation email to: {Email}", user.Email);
        // Non-critical error, the admin can provide the password manually
    }

    var userResponse = new { user.Id, user.Name, user.Email, Role = role.Name, user.CreatedAt, TemporaryPassword = randomPassword };
    var response = new ApiSuccessResponse<object>(
        Message: "User invited successfully. Temporary password has been sent via email",
        Data: userResponse,
        Timestamp: DateTime.UtcNow
    );

    return Results.Created($"/api/users/{user.Id}", response);
})
.WithName("InviteUser")
.WithOpenApi()
.WithSummary("Invite a new user")
.WithDescription("Creates a new user and sends an invitation email with a temporary password. Admin only.")
.RequireAuthorization("AdminOnly");

app.MapDelete("/api/users/{userId}", async (
    Guid userId, 
    ApplicationDbContext context, 
    IEmailService emailService, 
    ClaimsPrincipal claimsPrincipal, 
    ILogger<Program> logger) =>
{
    var adminIdString = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
    if (!Guid.TryParse(adminIdString, out var adminId))
    {
        return Results.Json(new ApiErrorResponse(
            Message: "Authorization failed",
            Errors: new List<string> { "Invalid or missing authentication token. Please log in again." },
            Timestamp: DateTime.UtcNow
        ), statusCode: 401);
    }

    if (userId == adminId)
    {
        return Results.BadRequest(new ApiErrorResponse(
            Message: "Cannot delete own account",
            Errors: new List<string> { "Administrators are not allowed to delete their own accounts." },
            Timestamp: DateTime.UtcNow
        ));
    }

    var user = await context.Users.FirstOrDefaultAsync(u => u.Id == userId);
    if (user == null)
    {
        return Results.NotFound();
    }

    user.IsActive = false; // Soft delete
    await context.SaveChangesAsync();

    // Send account deactivation notification email
    try
    {
        await emailService.SendAccountDeactivatedNotificationAsync(user.Email, user.Name);
        logger.LogInformation("Account deactivation notification sent to: {Email}", user.Email);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Failed to send account deactivation notification to: {Email}", user.Email);
        // Non-critical error, don't fail the deactivation
    }

    logger.LogInformation("User {UserId} deactivated by admin {AdminId}", userId, adminId);

    return Results.NoContent();
})
.WithName("DeleteUser")
.WithOpenApi()
.WithSummary("Delete a user")
.WithDescription("Soft-deletes a user by marking them as inactive. Admin only.")
.RequireAuthorization("AdminOnly");

// Additional API endpoint for validation testing
app.MapPost("/api/validate/email", (
    string email,
    IValidationService validationService) =>
{
    var isValid = validationService.IsValidEmail(email);
    var validation = new ValidationResultDto(
        IsValid: isValid,
        Errors: isValid ? new List<string>() : new List<string> { "Invalid email format" },
        Field: "email"
    );

    return Results.Ok(validation);
})
.WithName("ValidateEmail")
.WithOpenApi()
.WithSummary("Validate email format")
.WithDescription("Validates if an email address is in the correct format");

app.MapPost("/api/validate/password", (
    string password,
    IValidationService validationService) =>
{
    var validation = validationService.ValidatePasswordStrength(password);
    var result = new ValidationResultDto(
        IsValid: validation.IsValid,
        Errors: validation.IsValid ? new List<string>() : new List<string> { validation.ErrorMessage },
        Field: "password"
    );

    return Results.Ok(result);
})
.WithName("ValidatePassword")
.WithOpenApi()
.WithSummary("Validate password strength")
.WithDescription("Validates if a password meets the security requirements");

app.Run();
