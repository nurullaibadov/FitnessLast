using BenFitness.Domain.Common;

namespace BenFitness.Domain.Entities;

public class WorkoutExercise : BaseEntity
{
    public Guid WorkoutId { get; set; }
    public Guid ExerciseId { get; set; }
    public int OrderIndex { get; set; }
    public int? Sets { get; set; }
    public int? Reps { get; set; }
    public int? DurationSeconds { get; set; }
    public double? Weight { get; set; } // kg
    public int? RestSeconds { get; set; }
    public string? Notes { get; set; }

    // Navigation Properties
    public Workout Workout { get; set; } = null!;
    public Exercise Exercise { get; set; } = null!;
}

public class UserWorkout : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid WorkoutId { get; set; }
    public bool IsCompleted { get; set; } = false;
    public DateTime? ScheduledAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? Notes { get; set; }

    // Navigation Properties
    public User User { get; set; } = null!;
    public Workout Workout { get; set; } = null!;
}

public class WorkoutLog : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid WorkoutId { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
    public int DurationMinutes { get; set; }
    public int? CaloriesBurned { get; set; }
    public int? UserRating { get; set; } // 1-5
    public string? Notes { get; set; }
    public bool IsCompleted { get; set; } = false;

    // Navigation Properties
    public User User { get; set; } = null!;
    public Workout Workout { get; set; } = null!;
    public ICollection<ExerciseLog> ExerciseLogs { get; set; } = new List<ExerciseLog>();
}

public class ExerciseLog : BaseEntity
{
    public Guid WorkoutLogId { get; set; }
    public Guid ExerciseId { get; set; }
    public int SetNumber { get; set; }
    public int? Reps { get; set; }
    public double? Weight { get; set; }
    public int? DurationSeconds { get; set; }
    public string? Notes { get; set; }

    // Navigation Properties
    public WorkoutLog WorkoutLog { get; set; } = null!;
    public Exercise Exercise { get; set; } = null!;
}

public class FavoriteWorkout : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid WorkoutId { get; set; }

    // Navigation Properties
    public User User { get; set; } = null!;
    public Workout Workout { get; set; } = null!;
}
