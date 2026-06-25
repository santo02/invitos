using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Undangan.Application.DTOs.Auth;
using Undangan.Application.Interfaces;
using Undangan.Domain.Entities;

namespace Undangan.Application.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtService _jwtService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        IJwtService jwtService,
        ILogger<AuthService> logger)
    {
        _userManager = userManager;
        _jwtService = jwtService;
        _logger = logger;
    }

    public async Task<ApiResult<TokenResponse>> RegisterAsync(RegisterRequest request)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null)
            return ApiResult<TokenResponse>.Fail("Email sudah terdaftar.");

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return ApiResult<TokenResponse>.Fail(errors);
        }

        await _userManager.AddToRoleAsync(user, "User");

        _logger.LogInformation("User registered: {Email}", request.Email);
        return await BuildTokenResponse(user);
    }

    public async Task<ApiResult<TokenResponse>> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null)
            return ApiResult<TokenResponse>.Fail("Email atau password salah.");

        var isValid = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!isValid)
            return ApiResult<TokenResponse>.Fail("Email atau password salah.");

        _logger.LogInformation("User logged in: {Email}", request.Email);
        return await BuildTokenResponse(user);
    }

    public async Task<ApiResult> ForgotPasswordAsync(ForgotPasswordRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null)
        {
            // Don't reveal if user exists or not
            return ApiResult.Ok("Jika email terdaftar, link reset password akan dikirim.");
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);

        // In production, send email with token. For MVP, log it.
        _logger.LogInformation(
            "Password reset token generated for {Email}: {Token}",
            request.Email, token);

        return ApiResult.Ok("Jika email terdaftar, link reset password akan dikirim.");
    }

    public async Task<ApiResult> ResetPasswordAsync(ResetPasswordRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null)
            return ApiResult.Fail("Reset password gagal.");

        var result = await _userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return ApiResult.Fail(errors);
        }

        _logger.LogInformation("Password reset for: {Email}", request.Email);
        return ApiResult.Ok("Password berhasil direset.");
    }

    public async Task<UserDto?> GetCurrentUserAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null) return null;

        var roles = await _userManager.GetRolesAsync(user);
        return new UserDto(user.Id, user.FullName, user.Email!, roles.ToList());
    }

    public async Task<ApiResult> ChangePasswordAsync(string userId, ChangePasswordRequest request)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return ApiResult.Fail("User tidak ditemukan");

        var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return ApiResult.Fail(errors);
        }

        return ApiResult.Ok("Password berhasil diubah");
    }

    public async Task<ApiResult<UserDto>> UpdateProfileAsync(string userId, UpdateProfileRequest request)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return ApiResult<UserDto>.Fail("User tidak ditemukan");

        user.FullName = request.FullName.Trim();
        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return ApiResult<UserDto>.Fail(errors);
        }

        var roles = await _userManager.GetRolesAsync(user);
        var dto = new UserDto(user.Id, user.FullName, user.Email!, roles.ToList());
        return ApiResult<UserDto>.Ok(dto, "Profil berhasil diperbarui");
    }

    private async Task<ApiResult<TokenResponse>> BuildTokenResponse(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var token = _jwtService.GenerateToken(user, roles);
        var expiresAt = _jwtService.GetExpiration();

        var userDto = new UserDto(user.Id, user.FullName, user.Email!, roles.ToList());
        var response = new TokenResponse(token, expiresAt, userDto);

        return ApiResult<TokenResponse>.Ok(response);
    }
}
