using System.ComponentModel.DataAnnotations;

namespace Undangan.Application.DTOs.Auth;

public record RegisterRequest(
    [Required, StringLength(100)] string FullName,
    [Required, EmailAddress] string Email,
    [Required, StringLength(100, MinimumLength = 6)] string Password
);

public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password
);

public record ForgotPasswordRequest(
    [Required, EmailAddress] string Email
);

public record ResetPasswordRequest(
    [Required, EmailAddress] string Email,
    [Required] string Token,
    [Required, StringLength(100, MinimumLength = 6)] string NewPassword
);

public record TokenResponse(
    string Token,
    DateTime ExpiresAt,
    UserDto User
);

public record UserDto(
    Guid Id,
    string FullName,
    string Email,
    IReadOnlyList<string> Roles
);

public record ApiResult<T>(bool Success, string? Message, T? Data)
{
    public static ApiResult<T> Ok(T data, string? message = null) => new(true, message, data);
    public static ApiResult<T> Fail(string message) => new(false, message, default);
}

public record ApiResult(bool Success, string? Message)
{
    public static ApiResult Ok(string? message = null) => new(true, message);
    public static ApiResult Fail(string message) => new(false, message);
}

public record ChangePasswordRequest(
    [Required] string CurrentPassword,
    [Required, StringLength(100, MinimumLength = 6)] string NewPassword
);

public record UpdateProfileRequest(
    [Required, StringLength(100)] string FullName
);
