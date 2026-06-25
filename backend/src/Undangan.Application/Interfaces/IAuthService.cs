using Undangan.Application.DTOs.Auth;

namespace Undangan.Application.Interfaces;

public interface IAuthService
{
    Task<ApiResult<TokenResponse>> RegisterAsync(RegisterRequest request);
    Task<ApiResult<TokenResponse>> LoginAsync(LoginRequest request);
    Task<ApiResult> ForgotPasswordAsync(ForgotPasswordRequest request);
    Task<ApiResult> ResetPasswordAsync(ResetPasswordRequest request);
    Task<UserDto?> GetCurrentUserAsync(string userId);
    Task<ApiResult> ChangePasswordAsync(string userId, ChangePasswordRequest request);
    Task<ApiResult<UserDto>> UpdateProfileAsync(string userId, UpdateProfileRequest request);
}
