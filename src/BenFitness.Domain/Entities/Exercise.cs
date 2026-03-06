using BenFitness.Domain.Common;
using BenFitness.Domain.Enums;

namespace BenFitness.Domain.Entities;

public class Exercise : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Instructions { get; set; }
    public string? VideoUrl { get; set; }
    public string? ImageUrl { get; set; }
    public string? ThumbnailUrl { get; set; }
    public MuscleGroup PrimaryMuscleGroup { get; set; }
    public string? SecondaryMuscleGroups { get; set; } // JSON array string
    public DifficultyLevel DifficultyLevel { get; set; }
    public string? Equipment { get; set; }
    public int? CaloriesPerMinute { get; set; }
    public bool IsActive { get; set; } = true;
    public Guid? CategoryId { get; set; }
    public Guid CreatedByAdminId { get; set; }

    // Navigation Properties
    public Category? Category { get; set; }
    public ICollection<WorkoutExercise> WorkoutExercises { get; set; } = new List<WorkoutExercise>();
    public ICollection<ExerciseLog> ExerciseLogs { get; set; } = new List<ExerciseLog>();
}
