using BenFitness.Domain.Common;
using BenFitness.Domain.Enums;

namespace BenFitness.Domain.Entities;

public class Workout : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public string? VideoUrl { get; set; }
    public WorkoutType Type { get; set; }
    public DifficultyLevel DifficultyLevel { get; set; }
    public int DurationMinutes { get; set; }
    public int? EstimatedCalories { get; set; }
    public bool IsPremium { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public bool IsPublished { get; set; } = false;
    public Guid? CategoryId { get; set; }
    public Guid CreatedByAdminId { get; set; }
    public int ViewCount { get; set; } = 0;
    public double AverageRating { get; set; } = 0;
    public int RatingCount { get; set; } = 0;
    public string? Tags { get; set; } // JSON array string

    // Navigation Properties
    public Category? Category { get; set; }
    public ICollection<WorkoutExercise> WorkoutExercises { get; set; } = new List<WorkoutExercise>();
    public ICollection<UserWorkout> UserWorkouts { get; set; } = new List<UserWorkout>();
    public ICollection<WorkoutLog> WorkoutLogs { get; set; } = new List<WorkoutLog>();
    public ICollection<FavoriteWorkout> FavoriteWorkouts { get; set; } = new List<FavoriteWorkout>();
}
