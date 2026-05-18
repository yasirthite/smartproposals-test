using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace SmartProposalsApi.Services;

public interface IValidationService
{
    (bool IsValid, List<string> Errors) ValidateModel<T>(T model);
    bool IsValidEmail(string email);
    bool IsValidPassword(string password);
    bool IsValidName(string name);
    bool IsValidOtp(string otp);
    (bool IsValid, string ErrorMessage) ValidatePasswordStrength(string password);
    bool IsValidGuid(string guidString);
    bool IsValidGuid(Guid? guid);
    (bool IsValid, List<string> Errors) ValidateLoginRequest(string email, string password);
    (bool IsValid, List<string> Errors) ValidateRegisterRequest(string name, string email, string password);
    (bool IsValid, List<string> Errors) ValidateForgotPasswordRequest(string email);
    (bool IsValid, List<string> Errors) ValidateResetPasswordRequest(string email, string otp, string newPassword);
    (bool IsValid, List<string> Errors) ValidateChangePasswordRequest(string currentPassword, string newPassword);
    bool IsValidJwtClaims(Dictionary<string, string> claims);
    bool IsValidRole(string roleName);
    (bool IsValid, string ErrorMessage) ValidateUserInput(string input, string fieldName, int minLength = 1, int maxLength = 100);
}

public class ValidationService : IValidationService
{
    private readonly List<string> _validRoles = new() { "Admin", "User" };
    private readonly List<string> _requiredJwtClaims = new() { "id", "email", "name", "role" };

    public (bool IsValid, List<string> Errors) ValidateModel<T>(T model)
    {
        var validationResults = new List<ValidationResult>();
        var validationContext = new ValidationContext(model!);
        bool isValid = Validator.TryValidateObject(model!, validationContext, validationResults, true);
        
        var errors = validationResults.Select(vr => vr.ErrorMessage ?? "Unknown validation error").ToList();
        return (isValid, errors);
    }

    public bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        try
        {
            var emailAttribute = new EmailAddressAttribute();
            return emailAttribute.IsValid(email) && 
                   email.Length <= 100 && 
                   email.Length >= 5 &&
                   !email.Contains("..") && // No consecutive dots
                   !email.StartsWith(".") && // No leading dot
                   !email.EndsWith("."); // No trailing dot
        }
        catch
        {
            return false;
        }
    }

    public bool IsValidPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return false;

        // Password must be 8-100 characters with at least:
        // - One uppercase letter
        // - One lowercase letter  
        // - One digit
        // - One special character
        var passwordRegex = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,100}$";
        return Regex.IsMatch(password, passwordRegex);
    }

    public bool IsValidName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;

        // Name must be 2-50 characters, only letters and spaces
        var nameRegex = @"^[a-zA-Z\s]{2,50}$";
        var trimmedName = name.Trim();
        return Regex.IsMatch(trimmedName, nameRegex) && 
               !trimmedName.Contains("  ") && // No double spaces
               !trimmedName.StartsWith(" ") && // No leading spaces
               !trimmedName.EndsWith(" "); // No trailing spaces
    }

    public bool IsValidOtp(string otp)
    {
        if (string.IsNullOrWhiteSpace(otp))
            return false;

        // OTP must be exactly 6 digits
        var otpRegex = @"^\d{6}$";
        return Regex.IsMatch(otp, otpRegex);
    }

    public (bool IsValid, string ErrorMessage) ValidatePasswordStrength(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return (false, "Password is required");

        if (password.Length < 8)
            return (false, "Password must be at least 8 characters long");

        if (password.Length > 100)
            return (false, "Password cannot exceed 100 characters");

        if (!Regex.IsMatch(password, @"[a-z]"))
            return (false, "Password must contain at least one lowercase letter");

        if (!Regex.IsMatch(password, @"[A-Z]"))
            return (false, "Password must contain at least one uppercase letter");

        if (!Regex.IsMatch(password, @"\d"))
            return (false, "Password must contain at least one digit");

        if (!Regex.IsMatch(password, @"[@$!%*?&]"))
            return (false, "Password must contain at least one special character (@$!%*?&)");

        return (true, string.Empty);
    }

    public bool IsValidGuid(string guidString)
    {
        return Guid.TryParse(guidString, out _);
    }

    public bool IsValidGuid(Guid? guid)
    {
        return guid.HasValue && guid.Value != Guid.Empty;
    }

    public (bool IsValid, List<string> Errors) ValidateLoginRequest(string email, string password)
    {
        var errors = new List<string>();

        if (!IsValidEmail(email))
            errors.Add("Please enter a valid email address");

        if (string.IsNullOrWhiteSpace(password))
            errors.Add("Password is required");
        else if (password.Length < 6 || password.Length > 100)
            errors.Add("Password must be between 6 and 100 characters");

        return (errors.Count == 0, errors);
    }

    public (bool IsValid, List<string> Errors) ValidateRegisterRequest(string name, string email, string password)
    {
        var errors = new List<string>();

        if (!IsValidName(name))
            errors.Add("Name must be 2-50 characters and contain only letters and spaces");

        if (!IsValidEmail(email))
            errors.Add("Please enter a valid email address");

        var passwordValidation = ValidatePasswordStrength(password);
        if (!passwordValidation.IsValid)
            errors.Add(passwordValidation.ErrorMessage);

        return (errors.Count == 0, errors);
    }

    public (bool IsValid, List<string> Errors) ValidateForgotPasswordRequest(string email)
    {
        var errors = new List<string>();

        if (!IsValidEmail(email))
            errors.Add("Please enter a valid email address");

        return (errors.Count == 0, errors);
    }

    public (bool IsValid, List<string> Errors) ValidateResetPasswordRequest(string email, string otp, string newPassword)
    {
        var errors = new List<string>();

        if (!IsValidEmail(email))
            errors.Add("Please enter a valid email address");

        if (!IsValidOtp(otp))
            errors.Add("OTP must be exactly 6 digits");

        var passwordValidation = ValidatePasswordStrength(newPassword);
        if (!passwordValidation.IsValid)
            errors.Add(passwordValidation.ErrorMessage);

        return (errors.Count == 0, errors);
    }

    public (bool IsValid, List<string> Errors) ValidateChangePasswordRequest(string currentPassword, string newPassword)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(currentPassword))
            errors.Add("Current password is required");
        else if (currentPassword.Length < 6 || currentPassword.Length > 100)
            errors.Add("Current password must be between 6 and 100 characters");

        var passwordValidation = ValidatePasswordStrength(newPassword);
        if (!passwordValidation.IsValid)
            errors.Add(passwordValidation.ErrorMessage);

        if (!string.IsNullOrWhiteSpace(currentPassword) && !string.IsNullOrWhiteSpace(newPassword) && currentPassword == newPassword)
            errors.Add("New password must be different from current password");

        return (errors.Count == 0, errors);
    }

    public bool IsValidJwtClaims(Dictionary<string, string> claims)
    {
        if (claims == null || claims.Count == 0)
            return false;

        // Check if all required claims are present
        foreach (var requiredClaim in _requiredJwtClaims)
        {
            if (!claims.ContainsKey(requiredClaim) || string.IsNullOrWhiteSpace(claims[requiredClaim]))
                return false;
        }

        // Validate specific claim formats
        if (!IsValidGuid(claims["id"]))
            return false;

        if (!IsValidEmail(claims["email"]))
            return false;

        if (!IsValidRole(claims["role"]))
            return false;

        return true;
    }

    public bool IsValidRole(string roleName)
    {
        return !string.IsNullOrWhiteSpace(roleName) && _validRoles.Contains(roleName);
    }

    public (bool IsValid, string ErrorMessage) ValidateUserInput(string input, string fieldName, int minLength = 1, int maxLength = 100)
    {
        if (string.IsNullOrWhiteSpace(input))
            return (false, $"{fieldName} is required");

        if (input.Length < minLength)
            return (false, $"{fieldName} must be at least {minLength} characters long");

        if (input.Length > maxLength)
            return (false, $"{fieldName} cannot exceed {maxLength} characters");

        // Check for potentially dangerous characters
        if (input.Contains('<') || input.Contains('>') || input.Contains('&'))
            return (false, $"{fieldName} contains invalid characters");

        return (true, string.Empty);
    }
}