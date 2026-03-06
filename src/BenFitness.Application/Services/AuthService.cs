using AutoMapper;
using BCrypt.Net;
using BenFitness.Application.DTOs.Auth;
using BenFitness.Application.DTOs.User;
using BenFitness.Application.Interfaces.Repositories;
using BenFitness.Application.Interfaces.Services;
using BenFitness.Domain.Entities;
using BenFitness.Domain.Enums;

namespace BenFitness.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _uow;
    private readonly ITokenService _tokenService;
    private readonly IEmailService _emailService;
    private readonly IMapper _mapper;

    public AuthService(IUnitOfWork uow, ITokenService tokenService, IEmailService emailService, IMapper mapper)
    {
        _uow = uow;
        _tokenService = tokenService;
        _emailService = emailService;
        _mapper = mapper;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto)
    {
        if (dto.Password != dto.ConfirmPassword)
            throw new InvalidOperationException("Passwords do not match.");

        var existingUser = await _uow.Users.GetByEmailAsync(dto.Email.ToLower());
        if (existingUser != null)
            throw new InvalidOperationException("Email already registered.");

        var verificationToken = Guid.NewGuid().ToString("N");
        var user = new User
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Email = dto.Email.ToLower().Trim(),
            PhoneNumber = dto.PhoneNumber,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = UserRole.User,
            EmailVerificationToken = verificationToken,
            EmailVerificationTokenExpiry = DateTime.UtcNow.AddHours(24),
            IsEmailVerified = false
        };

        await _uow.Users.AddAsync(user);
        await _uow.SaveChangesAsync();

        // Send verification email (fire and forget)
        _ = _emailService.SendEmailVerificationAsync(user.Email, user.FirstName, verificationToken);

        return await GenerateAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
    {
        var user = await _uow.Users.GetByEmailAsync(dto.Email.ToLower());
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password.");

        if (!user.IsActive)
            throw new UnauthorizedAccessException("Account is deactivated. Please contact support.");

        if (user.Role == UserRole.Admin || user.Role == UserRole.SuperAdmin)
            throw new UnauthorizedAccessException("Please use the admin login endpoint.");

        user.LastLoginAt = DateTime.UtcNow;
        await _uow.Users.UpdateAsync(user);
        await _uow.SaveChangesAsync();

        return await GenerateAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto> AdminLoginAsync(AdminLoginRequestDto dto)
    {
        var user = await _uow.Users.GetByEmailAsync(dto.Email.ToLower());
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid credentials.");

        if (!user.IsActive)
            throw new UnauthorizedAccessException("Account is deactivated.");

        if (user.Role != UserRole.Admin && user.Role != UserRole.SuperAdmin)
            throw new UnauthorizedAccessException("Access denied. Admin privileges required.");

        user.LastLoginAt = DateTime.UtcNow;
        await _uow.Users.UpdateAsync(user);
        await _uow.SaveChangesAsync();

        return await GenerateAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto dto)
    {
        var user = await _uow.Users.GetByRefreshTokenAsync(dto.RefreshToken);
        if (user == null || user.RefreshTokenExpiry < DateTime.UtcNow)
            throw new UnauthorizedAccessException("Invalid or expired refresh token.");

        return await GenerateAuthResponseAsync(user);
    }

    public async Task LogoutAsync(Guid userId)
    {
        var user = await _uow.Users.GetByIdAsync(userId);
        if (user == null) return;

        user.RefreshToken = null;
        user.RefreshTokenExpiry = null;
        await _uow.Users.UpdateAsync(user);
        await _uow.SaveChangesAsync();
    }

    public async Task ForgotPasswordAsync(ForgotPasswordRequestDto dto)
    {
        var user = await _uow.Users.GetByEmailAsync(dto.Email.ToLower());
        if (user == null) return; // Don't reveal if email exists

        var token = Guid.NewGuid().ToString("N");
        user.PasswordResetToken = token;
        user.PasswordResetTokenExpiry = DateTime.UtcNow.AddHours(1);
        await _uow.Users.UpdateAsync(user);
        await _uow.SaveChangesAsync();

        _ = _emailService.SendPasswordResetAsync(user.Email, user.FirstName, token);
    }

    public async Task ResetPasswordAsync(ResetPasswordRequestDto dto)
    {
        if (dto.NewPassword != dto.ConfirmPassword)
            throw new InvalidOperationException("Passwords do not match.");

        var user = await _uow.Users.GetByPasswordResetTokenAsync(dto.Token);
        if (user == null || user.Email != dto.Email.ToLower())
            throw new InvalidOperationException("Invalid or expired reset token.");

        if (user.PasswordResetTokenExpiry < DateTime.UtcNow)
            throw new InvalidOperationException("Reset token has expired.");

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        user.PasswordResetToken = null;
        user.PasswordResetTokenExpiry = null;
        user.RefreshToken = null;
        await _uow.Users.UpdateAsync(user);
        await _uow.SaveChangesAsync();
    }

    public async Task VerifyEmailAsync(VerifyEmailRequestDto dto)
    {
        var user = await _uow.Users.GetByEmailVerificationTokenAsync(dto.Token);
        if (user == null || user.Email != dto.Email.ToLower())
            throw new InvalidOperationException("Invalid verification token.");

        if (user.EmailVerificationTokenExpiry < DateTime.UtcNow)
            throw new InvalidOperationException("Verification token has expired.");

        user.IsEmailVerified = true;
        user.EmailVerificationToken = null;
        user.EmailVerificationTokenExpiry = null;
        await _uow.Users.UpdateAsync(user);
        await _uow.SaveChangesAsync();

        _ = _emailService.SendWelcomeEmailAsync(user.Email, user.FirstName);
    }

    public async Task ChangePasswordAsync(Guid userId, ChangePasswordRequestDto dto)
    {
        if (dto.NewPassword != dto.ConfirmPassword)
            throw new InvalidOperationException("Passwords do not match.");

        var user = await _uow.Users.GetByIdAsync(userId);
        if (user == null) throw new KeyNotFoundException("User not found.");

        if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
            throw new UnauthorizedAccessException("Current password is incorrect.");

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        user.RefreshToken = null;
        await _uow.Users.UpdateAsync(user);
        await _uow.SaveChangesAsync();
    }

    public async Task ResendVerificationEmailAsync(string email)
    {
        var user = await _uow.Users.GetByEmailAsync(email.ToLower());
        if (user == null || user.IsEmailVerified) return;

        var token = Guid.NewGuid().ToString("N");
        user.EmailVerificationToken = token;
        user.EmailVerificationTokenExpiry = DateTime.UtcNow.AddHours(24);
        await _uow.Users.UpdateAsync(user);
        await _uow.SaveChangesAsync();

        _ = _emailService.SendEmailVerificationAsync(user.Email, user.FirstName, token);
    }

    private async Task<AuthResponseDto> GenerateAuthResponseAsync(User user)
    {
        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken();
        var refreshExpiry = DateTime.UtcNow.AddDays(30);

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = refreshExpiry;
        await _uow.Users.UpdateAsync(user);
        await _uow.SaveChangesAsync();

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            AccessTokenExpiry = DateTime.UtcNow.AddMinutes(60),
            RefreshTokenExpiry = refreshExpiry,
            User = _mapper.Map<UserAuthInfoDto>(user)
        };
    }
}
