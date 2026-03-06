using Microsoft.EntityFrameworkCore;
using BenFitness.Domain.Entities;
using BenFitness.Domain.Common;

namespace BenFitness.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Exercise> Exercises => Set<Exercise>();
    public DbSet<Workout> Workouts => Set<Workout>();
    public DbSet<WorkoutExercise> WorkoutExercises => Set<WorkoutExercise>();
    public DbSet<UserWorkout> UserWorkouts => Set<UserWorkout>();
    public DbSet<WorkoutLog> WorkoutLogs => Set<WorkoutLog>();
    public DbSet<ExerciseLog> ExerciseLogs => Set<ExerciseLog>();
    public DbSet<FavoriteWorkout> FavoriteWorkouts => Set<FavoriteWorkout>();
    public DbSet<SubscriptionPlanDetails> SubscriptionPlans => Set<SubscriptionPlanDetails>();
    public DbSet<UserSubscription> UserSubscriptions => Set<UserSubscription>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<UserProgress> UserProgress => Set<UserProgress>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Global query filter for soft delete
        modelBuilder.Entity<User>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Workout>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Exercise>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Category>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<WorkoutLog>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<UserSubscription>().HasQueryFilter(e => !e.IsDeleted);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Email).IsRequired().HasMaxLength(256);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PasswordHash).IsRequired();
        });

        // Category configuration
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasIndex(e => e.Name).IsUnique();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
        });

        // Exercise configuration
        modelBuilder.Entity<Exercise>(entity =>
        {
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.HasOne(e => e.Category)
                .WithMany(c => c.Exercises)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Workout configuration
        modelBuilder.Entity<Workout>(entity =>
        {
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.HasOne(e => e.Category)
                .WithMany(c => c.Workouts)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // WorkoutExercise configuration
        modelBuilder.Entity<WorkoutExercise>(entity =>
        {
            entity.HasOne(e => e.Workout)
                .WithMany(w => w.WorkoutExercises)
                .HasForeignKey(e => e.WorkoutId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Exercise)
                .WithMany(ex => ex.WorkoutExercises)
                .HasForeignKey(e => e.ExerciseId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // UserWorkout configuration
        modelBuilder.Entity<UserWorkout>(entity =>
        {
            entity.HasOne(e => e.User)
                .WithMany(u => u.UserWorkouts)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Workout)
                .WithMany(w => w.UserWorkouts)
                .HasForeignKey(e => e.WorkoutId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // WorkoutLog configuration
        modelBuilder.Entity<WorkoutLog>(entity =>
        {
            entity.HasOne(e => e.User)
                .WithMany(u => u.WorkoutLogs)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Workout)
                .WithMany(w => w.WorkoutLogs)
                .HasForeignKey(e => e.WorkoutId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ExerciseLog configuration
        modelBuilder.Entity<ExerciseLog>(entity =>
        {
            entity.HasOne(e => e.WorkoutLog)
                .WithMany(wl => wl.ExerciseLogs)
                .HasForeignKey(e => e.WorkoutLogId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Exercise)
                .WithMany(ex => ex.ExerciseLogs)
                .HasForeignKey(e => e.ExerciseId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // FavoriteWorkout configuration
        modelBuilder.Entity<FavoriteWorkout>(entity =>
        {
            entity.HasIndex(e => new { e.UserId, e.WorkoutId }).IsUnique();
            entity.HasOne(e => e.User)
                .WithMany(u => u.FavoriteWorkouts)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Workout)
                .WithMany(w => w.FavoriteWorkouts)
                .HasForeignKey(e => e.WorkoutId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Subscription configurations
        modelBuilder.Entity<SubscriptionPlanDetails>(entity =>
        {
            entity.Property(e => e.Price).HasPrecision(18, 2);
        });

        modelBuilder.Entity<UserSubscription>(entity =>
        {
            entity.Property(e => e.AmountPaid).HasPrecision(18, 2);
            entity.HasOne(e => e.User)
                .WithMany(u => u.Subscriptions)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Plan)
                .WithMany(p => p.UserSubscriptions)
                .HasForeignKey(e => e.PlanId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Notification configuration
        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasOne(e => e.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // UserProgress configuration
        modelBuilder.Entity<UserProgress>(entity =>
        {
            entity.HasOne(e => e.User)
                .WithMany(u => u.ProgressRecords)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed data
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        var adminId = Guid.Parse("00000000-0000-0000-0000-000000000001");
        // BCrypt hash for "Admin@123456"
        var adminPasswordHash = "$2a$11$rBnl9ZYfAzHBQJ2v2Ywz4.YmgXMjOFlIqpXTJE6R1FoEXg9rJ02yS";

        modelBuilder.Entity<User>().HasData(new User
        {
            Id = adminId,
            FirstName = "Super",
            LastName = "Admin",
            Email = "admin@benfitness.com",
            PasswordHash = adminPasswordHash,
            Role = Domain.Enums.UserRole.SuperAdmin,
            IsEmailVerified = true,
            IsActive = true,
            CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });

        var categories = new[]
        {
            new Category { Id = Guid.NewGuid(), Name = "Strength Training", Description = "Build muscle and strength", SortOrder = 1, IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Category { Id = Guid.NewGuid(), Name = "Cardio", Description = "Improve cardiovascular fitness", SortOrder = 2, IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Category { Id = Guid.NewGuid(), Name = "Yoga & Flexibility", Description = "Improve flexibility and mindfulness", SortOrder = 3, IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Category { Id = Guid.NewGuid(), Name = "HIIT", Description = "High intensity interval training", SortOrder = 4, IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
        };
        modelBuilder.Entity<Category>().HasData(categories);

        var plans = new[]
        {
            new SubscriptionPlanDetails { Id = Guid.NewGuid(), Name = "Free", Plan = Domain.Enums.SubscriptionPlan.Free, Price = 0, Currency = "USD", DurationDays = 36500, AllowPremiumWorkouts = false, IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new SubscriptionPlanDetails { Id = Guid.NewGuid(), Name = "Basic Monthly", Plan = Domain.Enums.SubscriptionPlan.Basic, Price = 9.99m, Currency = "USD", DurationDays = 30, AllowPremiumWorkouts = false, MaxWorkoutsPerMonth = 20, IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new SubscriptionPlanDetails { Id = Guid.NewGuid(), Name = "Premium Monthly", Plan = Domain.Enums.SubscriptionPlan.Premium, Price = 19.99m, Currency = "USD", DurationDays = 30, AllowPremiumWorkouts = true, IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new SubscriptionPlanDetails { Id = Guid.NewGuid(), Name = "Elite Yearly", Plan = Domain.Enums.SubscriptionPlan.Elite, Price = 149.99m, Currency = "USD", DurationDays = 365, AllowPremiumWorkouts = true, IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
        };
        modelBuilder.Entity<SubscriptionPlanDetails>().HasData(plans);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries<BaseEntity>()
            .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
                entry.Entity.CreatedAt = DateTime.UtcNow;
            else
                entry.Entity.UpdatedAt = DateTime.UtcNow;
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}
