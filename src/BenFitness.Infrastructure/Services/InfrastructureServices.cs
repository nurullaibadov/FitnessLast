using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using BenFitness.Application.Interfaces.Services;
using BenFitness.Domain.Entities;
using MailKit.Net.Smtp;
using MimeKit;

namespace BenFitness.Infrastructure.Services;

public class TokenService : ITokenService
{
    private readonly IConfiguration _config;

    public TokenService(IConfiguration config)
    {
        _config = config;
    }

    public string GenerateAccessToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Secret"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
            new Claim("firstName", user.FirstName),
            new Claim("lastName", user.LastName),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(_config["Jwt:AccessTokenExpiryMinutes"] ?? "60")),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        var randomBytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        return Convert.ToBase64String(randomBytes);
    }

    public Guid? GetUserIdFromToken(string token)
    {
        try
        {
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);
            var sub = jwt.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub)?.Value;
            return sub != null ? Guid.Parse(sub) : null;
        }
        catch { return null; }
    }

    public bool ValidateToken(string token)
    {
        try
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Secret"]!));
            var handler = new JwtSecurityTokenHandler();
            handler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = key,
                ValidateIssuer = true,
                ValidIssuer = _config["Jwt:Issuer"],
                ValidateAudience = true,
                ValidAudience = _config["Jwt:Audience"],
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out _);
            return true;
        }
        catch { return false; }
    }
}

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;

    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    private async Task SendAsync(string toEmail, string toName, string subject, string body)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_config["Email:FromName"], _config["Email:FromAddress"]));
        message.To.Add(new MailboxAddress(toName, toEmail));
        message.Subject = subject;
        message.Body = new TextPart("html") { Text = body };

        using var client = new SmtpClient();
        await client.ConnectAsync(_config["Email:SmtpHost"], int.Parse(_config["Email:SmtpPort"] ?? "587"), MailKit.Security.SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(_config["Email:Username"], _config["Email:Password"]);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }

    public async Task SendEmailVerificationAsync(string email, string name, string token)
    {
        var verifyUrl = $"{_config["App:FrontendUrl"]}/verify-email?email={Uri.EscapeDataString(email)}&token={Uri.EscapeDataString(token)}";
        var body = $@"
            <h2>Welcome to BenFitness, {name}!</h2>
            <p>Please verify your email address by clicking the button below:</p>
            <a href='{verifyUrl}' style='background:#4CAF50;color:white;padding:15px 30px;text-decoration:none;border-radius:5px;'>
                Verify Email
            </a>
            <p>This link expires in 24 hours.</p>
            <p>If you didn't create an account, you can safely ignore this email.</p>";
        await SendAsync(email, name, "Verify Your Email - BenFitness", body);
    }

    public async Task SendPasswordResetAsync(string email, string name, string token)
    {
        var resetUrl = $"{_config["App:FrontendUrl"]}/reset-password?email={Uri.EscapeDataString(email)}&token={Uri.EscapeDataString(token)}";
        var body = $@"
            <h2>Password Reset Request</h2>
            <p>Hi {name}, we received a request to reset your password.</p>
            <a href='{resetUrl}' style='background:#2196F3;color:white;padding:15px 30px;text-decoration:none;border-radius:5px;'>
                Reset Password
            </a>
            <p>This link expires in 1 hour.</p>
            <p>If you didn't request this, please ignore this email.</p>";
        await SendAsync(email, name, "Password Reset - BenFitness", body);
    }

    public async Task SendWelcomeEmailAsync(string email, string name)
    {
        var body = $@"
            <h2>Welcome to BenFitness!</h2>
            <p>Hi {name}, your account has been verified successfully.</p>
            <p>Start your fitness journey today!</p>
            <a href='{_config["App:FrontendUrl"]}' style='background:#FF5722;color:white;padding:15px 30px;text-decoration:none;border-radius:5px;'>
                Start Working Out
            </a>";
        await SendAsync(email, name, "Welcome to BenFitness!", body);
    }

    public async Task SendSubscriptionConfirmationAsync(string email, string name, string planName, DateTime expiryDate)
    {
        var body = $@"
            <h2>Subscription Confirmed!</h2>
            <p>Hi {name}, your <strong>{planName}</strong> subscription is now active.</p>
            <p>Your subscription is valid until: <strong>{expiryDate:MMMM dd, yyyy}</strong></p>
            <p>Enjoy unlimited access to premium workouts!</p>";
        await SendAsync(email, name, "Subscription Confirmed - BenFitness", body);
    }
}

public class FileService : IFileService
{
    private readonly IConfiguration _config;
    private readonly string _uploadPath;

    public FileService(IConfiguration config)
    {
        _config = config;
        _uploadPath = _config["FileStorage:UploadPath"] ?? "wwwroot/uploads";
        Directory.CreateDirectory(_uploadPath);
    }

    public async Task<string> UploadImageAsync(Stream stream, string fileName, string folder)
    {
        var ext = Path.GetExtension(fileName).ToLower();
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        if (!allowedExtensions.Contains(ext))
            throw new ArgumentException("Invalid file type. Only images are allowed.");

        var uniqueFileName = $"{Guid.NewGuid()}{ext}";
        var folderPath = Path.Combine(_uploadPath, folder);
        Directory.CreateDirectory(folderPath);

        var filePath = Path.Combine(folderPath, uniqueFileName);
        using var fileStream = new FileStream(filePath, FileMode.Create);
        await stream.CopyToAsync(fileStream);

        var baseUrl = _config["App:BaseUrl"] ?? "https://localhost:5001";
        return $"{baseUrl}/uploads/{folder}/{uniqueFileName}";
    }

    public async Task DeleteFileAsync(string fileUrl)
    {
        try
        {
            var baseUrl = _config["App:BaseUrl"] ?? "https://localhost:5001";
            var relativePath = fileUrl.Replace(baseUrl, "").TrimStart('/');
            var fullPath = Path.Combine("wwwroot", relativePath);
            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }
        catch { /* Log error but don't throw */ }
        await Task.CompletedTask;
    }
}
