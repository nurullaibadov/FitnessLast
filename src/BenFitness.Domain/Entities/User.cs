using BenFitness.Domain.Common;
using BenFitness.Domain.Enums;

namespace BenFitness.Domain.Entities;

public class User : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? ProfileImageUrl { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public Gender? Gender { get; set; }
    public double? Height { get; set; } // cm
    public double? Weight { get; set; } // kg
    public FitnessLevel FitnessLevel { get; set; } = FitnessLevel.Beginner;
    public GoalType? FitnessGoal { get; set; }
    public UserRole Role { get; set; } = UserRole.User;
    public bool IsEmailVerified { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public string? EmailVerificationToken { get; set; }
    public DateTime? EmailVerificationTokenExpiry { get; set; }
    public string? PasswordResetToken { get; set; }
    public DateTime? PasswordResetTokenExpiry { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }
    public DateTime? LastLoginAt { get; set; }

    // Navigation Properties
    public ICollection<UserWorkout> UserWorkouts { get; set; } = new List<UserWorkout>();
    public ICollection<WorkoutLog> WorkoutLogs { get; set; } = new List<WorkoutLog>();
    public ICollection<UserSubscription> Subscriptions { get; set; } = new List<UserSubscription>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    public ICollection<UserProgress> ProgressRecords { get; set; } = new List<UserProgress>();
    public ICollection<FavoriteWorkout> FavoriteWorkouts { get; set; } = new List<FavoriteWorkout>();
}
