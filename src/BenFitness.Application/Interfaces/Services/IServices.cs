using BenFitness.Application.DTOs.Auth;
using BenFitness.Application.DTOs.User;
using BenFitness.Application.DTOs.Workout;
using BenFitness.Application.DTOs.Exercise;
using BenFitness.Application.DTOs.Category;
using BenFitness.Application.DTOs.Subscription;
using BenFitness.Application.DTOs.Dashboard;
using BenFitness.Application.DTOs.Common;
using BenFitness.Domain.Entities;

namespace BenFitness.Application.Interfaces.Services;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto);
    Task<AuthResponseDto> LoginAsync(LoginRequestDto dto);
    Task<AuthResponseDto> AdminLoginAsync(AdminLoginRequestDto dto);
    Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto dto);
    Task LogoutAsync(Guid userId);
    Task ForgotPasswordAsync(ForgotPasswordRequestDto dto);
    Task ResetPasswordAsync(ResetPasswordRequestDto dto);
    Task VerifyEmailAsync(VerifyEmailRequestDto dto);
    Task ChangePasswordAsync(Guid userId, ChangePasswordRequestDto dto);
    Task ResendVerificationEmailAsync(string email);
}

public interface ITokenService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    Guid? GetUserIdFromToken(string token);
    bool ValidateToken(string token);
}

public interface IUserService
{
    Task<UserProfileDto> GetProfileAsync(Guid userId);
    Task<UserProfileDto> UpdateProfileAsync(Guid userId, UpdateProfileRequestDto dto);
    Task<string> UploadProfileImageAsync(Guid userId, Stream imageStream, string fileName);
    Task<UserStatsDto> GetUserStatsAsync(Guid userId);
    Task<PagedResult<UserListDto>> GetAllUsersAsync(PaginationParams pagination);
    Task<UserProfileDto> GetUserByIdAsync(Guid userId);
    Task<UserProfileDto> AdminCreateUserAsync(AdminCreateUserDto dto);
    Task<UserProfileDto> AdminUpdateUserAsync(Guid userId, AdminUpdateUserDto dto);
    Task DeleteUserAsync(Guid userId);
    Task ToggleUserActiveAsync(Guid userId);
}

public interface IWorkoutService
{
    Task<WorkoutDto> GetByIdAsync(Guid id, Guid? userId = null);
    Task<PagedResult<WorkoutDto>> GetAllAsync(PaginationParams pagination, bool? isPremium = null, Guid? categoryId = null, string? type = null);
    Task<WorkoutDto> CreateAsync(CreateWorkoutDto dto, Guid adminId);
    Task<WorkoutDto> UpdateAsync(Guid id, UpdateWorkoutDto dto);
    Task DeleteAsync(Guid id);
    Task PublishAsync(Guid id);
    Task UnpublishAsync(Guid id);
    Task<WorkoutLogResponseDto> LogWorkoutAsync(Guid userId, WorkoutLogRequestDto dto);
    Task<PagedResult<WorkoutLogResponseDto>> GetUserLogsAsync(Guid userId, PaginationParams pagination);
    Task ToggleFavoriteAsync(Guid userId, Guid workoutId);
    Task<PagedResult<WorkoutDto>> GetFavoritesAsync(Guid userId, PaginationParams pagination);
}

public interface IExerciseService
{
    Task<ExerciseDto> GetByIdAsync(Guid id);
    Task<PagedResult<ExerciseDto>> GetAllAsync(PaginationParams pagination, Guid? categoryId = null, string? muscleGroup = null);
    Task<ExerciseDto> CreateAsync(CreateExerciseDto dto, Guid adminId);
    Task<ExerciseDto> UpdateAsync(Guid id, UpdateExerciseDto dto);
    Task DeleteAsync(Guid id);
}

public interface ICategoryService
{
    Task<IEnumerable<CategoryDto>> GetAllAsync();
    Task<CategoryDto> GetByIdAsync(Guid id);
    Task<CategoryDto> CreateAsync(CreateCategoryDto dto);
    Task<CategoryDto> UpdateAsync(Guid id, UpdateCategoryDto dto);
    Task DeleteAsync(Guid id);
}

public interface ISubscriptionService
{
    Task<IEnumerable<SubscriptionPlanDto>> GetPlansAsync();
    Task<SubscriptionPlanDto> GetPlanByIdAsync(Guid id);
    Task<SubscriptionPlanDto> CreatePlanAsync(CreateSubscriptionPlanDto dto);
    Task<SubscriptionPlanDto> UpdatePlanAsync(Guid id, CreateSubscriptionPlanDto dto);
    Task DeletePlanAsync(Guid id);
    Task<UserSubscriptionDto?> GetUserActiveSubscriptionAsync(Guid userId);
    Task<UserSubscriptionDto> PurchaseSubscriptionAsync(Guid userId, PurchaseSubscriptionDto dto);
    Task CancelSubscriptionAsync(Guid userId, string? reason = null);
    Task<IEnumerable<UserSubscriptionDto>> GetUserSubscriptionHistoryAsync(Guid userId);
}

public interface INotificationService
{
    Task<IEnumerable<NotificationDto>> GetUserNotificationsAsync(Guid userId);
    Task MarkAsReadAsync(Guid userId, Guid notificationId);
    Task MarkAllAsReadAsync(Guid userId);
    Task<int> GetUnreadCountAsync(Guid userId);
    Task SendNotificationAsync(Guid userId, string title, string message, string type);
    Task SendNotificationToAllAsync(string title, string message, string type);
}

public interface IProgressService
{
    Task<IEnumerable<UserProgressDto>> GetUserProgressAsync(Guid userId);
    Task<UserProgressDto> AddProgressAsync(Guid userId, CreateUserProgressDto dto);
    Task DeleteProgressAsync(Guid userId, Guid progressId);
}

public interface IDashboardService
{
    Task<AdminDashboardDto> GetAdminDashboardAsync();
}

public interface IEmailService
{
    Task SendEmailVerificationAsync(string email, string name, string token);
    Task SendPasswordResetAsync(string email, string name, string token);
    Task SendWelcomeEmailAsync(string email, string name);
    Task SendSubscriptionConfirmationAsync(string email, string name, string planName, DateTime expiryDate);
}

public interface IFileService
{
    Task<string> UploadImageAsync(Stream stream, string fileName, string folder);
    Task DeleteFileAsync(string fileUrl);
}
