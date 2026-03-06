using BenFitness.Domain.Common;

namespace BenFitness.Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public string? IconUrl { get; set; }
    public int SortOrder { get; set; } = 0;
    public bool IsActive { get; set; } = true;

    // Navigation Properties
    public ICollection<Workout> Workouts { get; set; } = new List<Workout>();
    public ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
}
