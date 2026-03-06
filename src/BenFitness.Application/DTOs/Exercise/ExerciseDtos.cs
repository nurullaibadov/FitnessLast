using BenFitness.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace BenFitness.Application.DTOs.Exercise;

public class ExerciseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Instructions { get; set; }
    public string? VideoUrl { get; set; }
    public string? ImageUrl { get; set; }
    public string? ThumbnailUrl { get; set; }
    public string PrimaryMuscleGroup { get; set; } = string.Empty;
    public List<string> SecondaryMuscleGroups { get; set; } = new();
    public string DifficultyLevel { get; set; } = string.Empty;
    public string? Equipment { get; set; }
    public int? CaloriesPerMinute { get; set; }
    public string? CategoryName { get; set; }
    public Guid? CategoryId { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateExerciseDto
{
    [Required] public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Instructions { get; set; }
    public string? VideoUrl { get; set; }
    public string? ImageUrl { get; set; }
    public string? ThumbnailUrl { get; set; }
    [Required] public MuscleGroup PrimaryMuscleGroup { get; set; }
    public List<MuscleGroup> SecondaryMuscleGroups { get; set; } = new();
    [Required] public DifficultyLevel DifficultyLevel { get; set; }
    public string? Equipment { get; set; }
    public int? CaloriesPerMinute { get; set; }
    public Guid? CategoryId { get; set; }
}

public class UpdateExerciseDto : CreateExerciseDto
{
    public bool IsActive { get; set; } = true;
}
