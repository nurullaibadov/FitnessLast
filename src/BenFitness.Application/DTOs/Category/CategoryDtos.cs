using System.ComponentModel.DataAnnotations;

namespace BenFitness.Application.DTOs.Category;

public class CategoryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public string? IconUrl { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
    public int WorkoutCount { get; set; }
    public int ExerciseCount { get; set; }
}

public class CreateCategoryDto
{
    [Required] public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public string? IconUrl { get; set; }
    public int SortOrder { get; set; } = 0;
}

public class UpdateCategoryDto : CreateCategoryDto
{
    public bool IsActive { get; set; } = true;
}
