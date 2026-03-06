using BenFitness.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace BenFitness.Application.DTOs.Workout;

public class WorkoutDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public string? VideoUrl { get; set; }
    public string Type { get; set; } = string.Empty;
    public string DifficultyLevel { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public int? EstimatedCalories { get; set; }
    public bool IsPremium { get; set; }
    public string? CategoryName { get; set; }
    public Guid? CategoryId { get; set; }
    public int ViewCount { get; set; }
    public double AverageRating { get; set; }
    public int RatingCount { get; set; }
    public List<string> Tags { get; set; } = new();
    public List<WorkoutExerciseDto> Exercises { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class WorkoutExerciseDto
{
    public Guid ExerciseId { get; set; }
    public string ExerciseName { get; set; } = string.Empty;
    public string? ExerciseImageUrl { get; set; }
    public int OrderIndex { get; set; }
    public int? Sets { get; set; }
    public int? Reps { get; set; }
    public int? DurationSeconds { get; set; }
    public double? Weight { get; set; }
    public int? RestSeconds { get; set; }
    public string? Notes { get; set; }
}

public class CreateWorkoutDto
{
    [Required] public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public string? VideoUrl { get; set; }
    [Required] public WorkoutType Type { get; set; }
    [Required] public DifficultyLevel DifficultyLevel { get; set; }
    [Required, Range(1, 300)] public int DurationMinutes { get; set; }
    public int? EstimatedCalories { get; set; }
    public bool IsPremium { get; set; } = false;
    public Guid? CategoryId { get; set; }
    public List<string> Tags { get; set; } = new();
    public List<CreateWorkoutExerciseDto> Exercises { get; set; } = new();
}

public class CreateWorkoutExerciseDto
{
    [Required] public Guid ExerciseId { get; set; }
    [Required] public int OrderIndex { get; set; }
    public int? Sets { get; set; }
    public int? Reps { get; set; }
    public int? DurationSeconds { get; set; }
    public double? Weight { get; set; }
    public int? RestSeconds { get; set; }
    public string? Notes { get; set; }
}

public class UpdateWorkoutDto : CreateWorkoutDto
{
    public bool IsPublished { get; set; }
}

public class WorkoutLogRequestDto
{
    [Required] public Guid WorkoutId { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? FinishedAt { get; set; }
    public int DurationMinutes { get; set; }
    public int? CaloriesBurned { get; set; }
    public int? UserRating { get; set; }
    public string? Notes { get; set; }
    public List<ExerciseLogDto> ExerciseLogs { get; set; } = new();
}

public class ExerciseLogDto
{
    public Guid ExerciseId { get; set; }
    public int SetNumber { get; set; }
    public int? Reps { get; set; }
    public double? Weight { get; set; }
    public int? DurationSeconds { get; set; }
    public string? Notes { get; set; }
}

public class WorkoutLogResponseDto
{
    public Guid Id { get; set; }
    public string WorkoutName { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
    public int DurationMinutes { get; set; }
    public int? CaloriesBurned { get; set; }
    public int? UserRating { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
}
