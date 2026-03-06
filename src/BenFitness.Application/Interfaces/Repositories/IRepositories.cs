using BenFitness.Domain.Entities;
using BenFitness.Application.DTOs.Common;

namespace BenFitness.Application.Interfaces.Repositories;

public interface IGenericRepository<T> where T : class
{
    Task<T?> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    Task<T> UpdateAsync(T entity);
    Task DeleteAsync(T entity);
    Task<bool> ExistsAsync(Guid id);
}

public interface IUserRepository : IGenericRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByRefreshTokenAsync(string refreshToken);
    Task<User?> GetByPasswordResetTokenAsync(string token);
    Task<User?> GetByEmailVerificationTokenAsync(string token);
    Task<PagedResult<User>> GetPagedAsync(PaginationParams pagination);
    Task<User?> GetWithSubscriptionsAsync(Guid userId);
    Task<int> GetTotalCountAsync();
    Task<int> GetNewUsersCountAsync(DateTime from, DateTime to);
}

public interface IWorkoutRepository : IGenericRepository<Workout>
{
    Task<Workout?> GetWithExercisesAsync(Guid id);
    Task<PagedResult<Workout>> GetPagedAsync(PaginationParams pagination, bool? isPremium = null, Guid? categoryId = null, string? type = null);
    Task<IEnumerable<Workout>> GetTopWorkoutsAsync(int count);
    Task IncrementViewCountAsync(Guid workoutId);
}

public interface IExerciseRepository : IGenericRepository<Exercise>
{
    Task<PagedResult<Exercise>> GetPagedAsync(PaginationParams pagination, Guid? categoryId = null, string? muscleGroup = null);
}

public interface ICategoryRepository : IGenericRepository<Category>
{
    Task<IEnumerable<Category>> GetActiveCategoriesAsync();
    Task<Category?> GetByNameAsync(string name);
}

public interface IWorkoutLogRepository : IGenericRepository<WorkoutLog>
{
    Task<IEnumerable<WorkoutLog>> GetUserLogsAsync(Guid userId, int count = 10);
    Task<PagedResult<WorkoutLog>> GetPagedUserLogsAsync(Guid userId, PaginationParams pagination);
    Task<WorkoutLog?> GetWithExerciseLogsAsync(Guid id);
}

public interface ISubscriptionRepository : IGenericRepository<UserSubscription>
{
    Task<UserSubscription?> GetActiveSubscriptionAsync(Guid userId);
    Task<IEnumerable<SubscriptionPlanDetails>> GetActivePlansAsync();
    Task<SubscriptionPlanDetails?> GetPlanByIdAsync(Guid planId);
}

public interface INotificationRepository : IGenericRepository<Notification>
{
    Task<IEnumerable<Notification>> GetUserNotificationsAsync(Guid userId, int count = 20);
    Task MarkAllAsReadAsync(Guid userId);
    Task<int> GetUnreadCountAsync(Guid userId);
}

public interface IUserProgressRepository : IGenericRepository<UserProgress>
{
    Task<IEnumerable<UserProgress>> GetUserProgressAsync(Guid userId, int count = 20);
}

public interface IFavoriteWorkoutRepository : IGenericRepository<FavoriteWorkout>
{
    Task<bool> IsFavoriteAsync(Guid userId, Guid workoutId);
    Task<IEnumerable<FavoriteWorkout>> GetUserFavoritesAsync(Guid userId);
    Task RemoveAsync(Guid userId, Guid workoutId);
}

public interface IUnitOfWork : IDisposable
{
    IUserRepository Users { get; }
    IWorkoutRepository Workouts { get; }
    IExerciseRepository Exercises { get; }
    ICategoryRepository Categories { get; }
    IWorkoutLogRepository WorkoutLogs { get; }
    ISubscriptionRepository Subscriptions { get; }
    INotificationRepository Notifications { get; }
    IUserProgressRepository UserProgress { get; }
    IFavoriteWorkoutRepository FavoriteWorkouts { get; }
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
