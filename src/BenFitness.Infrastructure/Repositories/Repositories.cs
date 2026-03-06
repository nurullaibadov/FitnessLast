using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using BenFitness.Application.Interfaces.Repositories;
using BenFitness.Application.DTOs.Common;
using BenFitness.Domain.Entities;
using BenFitness.Domain.Enums;
using BenFitness.Infrastructure.Data;

namespace BenFitness.Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(Guid id) => await _dbSet.FindAsync(id);
    public virtual async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.ToListAsync();

    public virtual async Task<T> AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        return entity;
    }

    public virtual async Task<T> UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
        return await Task.FromResult(entity);
    }

    public virtual async Task DeleteAsync(T entity)
    {
        _dbSet.Remove(entity);
        await Task.CompletedTask;
    }

    public virtual async Task<bool> ExistsAsync(Guid id)
    {
        var entity = await _dbSet.FindAsync(id);
        return entity != null;
    }
}

public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context) { }

    public async Task<User?> GetByEmailAsync(string email)
    {
        // Convert to lower BEFORE entering the lambda — no method call inside expression tree
        var emailLower = email.ToLower();
        return await _dbSet.FirstOrDefaultAsync(u => u.Email == emailLower);
    }

    public async Task<User?> GetByRefreshTokenAsync(string refreshToken) =>
        await _dbSet.FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);

    public async Task<User?> GetByPasswordResetTokenAsync(string token) =>
        await _dbSet.FirstOrDefaultAsync(u => u.PasswordResetToken == token);

    public async Task<User?> GetByEmailVerificationTokenAsync(string token) =>
        await _dbSet.FirstOrDefaultAsync(u => u.EmailVerificationToken == token);

    public async Task<PagedResult<User>> GetPagedAsync(PaginationParams pagination)
    {
        var query = _dbSet.AsQueryable();

        var search = pagination.Search;
        if (!string.IsNullOrEmpty(search))
            query = query.Where(u =>
                u.FirstName.Contains(search) ||
                u.LastName.Contains(search) ||
                u.Email.Contains(search));

        var totalCount = await query.CountAsync();

        var sortBy = pagination.SortBy != null ? pagination.SortBy.ToLower() : string.Empty;
        var desc = pagination.SortDescending;

        if (sortBy == "email")
            query = desc ? query.OrderByDescending(u => u.Email) : query.OrderBy(u => u.Email);
        else if (sortBy == "name")
            query = desc ? query.OrderByDescending(u => u.FirstName) : query.OrderBy(u => u.FirstName);
        else
            query = desc ? query.OrderByDescending(u => u.CreatedAt) : query.OrderBy(u => u.CreatedAt);

        var items = await query
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        return new PagedResult<User>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize
        };
    }

    public async Task<User?> GetWithSubscriptionsAsync(Guid userId) =>
        await _dbSet
            .Include(u => u.Subscriptions).ThenInclude(s => s.Plan)
            .FirstOrDefaultAsync(u => u.Id == userId);

    public async Task<int> GetTotalCountAsync() => await _dbSet.CountAsync();

    public async Task<int> GetNewUsersCountAsync(DateTime from, DateTime to) =>
        await _dbSet.CountAsync(u => u.CreatedAt >= from && u.CreatedAt <= to);
}

public class WorkoutRepository : GenericRepository<Workout>, IWorkoutRepository
{
    public WorkoutRepository(AppDbContext context) : base(context) { }

    public async Task<Workout?> GetWithExercisesAsync(Guid id)
    {
        var workout = await _dbSet
            .Include(w => w.Category)
            .Include(w => w.WorkoutExercises)
                .ThenInclude(we => we.Exercise)
            .FirstOrDefaultAsync(w => w.Id == id);

        // Sort in memory — EF Core does not support OrderBy inside Include
        if (workout != null)
            workout.WorkoutExercises = workout.WorkoutExercises
                .OrderBy(we => we.OrderIndex).ToList();

        return workout;
    }

    public async Task<PagedResult<Workout>> GetPagedAsync(
        PaginationParams pagination,
        bool? isPremium = null,
        Guid? categoryId = null,
        string? type = null)
    {
        var query = _dbSet.Include(w => w.Category).AsQueryable();

        var search = pagination.Search;
        if (!string.IsNullOrEmpty(search))
            query = query.Where(w =>
                w.Name.Contains(search) ||
                (w.Description != null && w.Description.Contains(search)));

        if (isPremium.HasValue)
        {
            var pVal = isPremium.Value;
            query = query.Where(w => w.IsPremium == pVal);
        }

        if (categoryId.HasValue)
        {
            var cVal = categoryId.Value;
            query = query.Where(w => w.CategoryId == cVal);
        }

        // Compare enum value directly — avoid .ToString() inside expression tree
        if (!string.IsNullOrEmpty(type) && Enum.TryParse<WorkoutType>(type, true, out var workoutType))
        {
            query = query.Where(w => w.Type == workoutType);
        }

        query = query.Where(w => w.IsPublished && w.IsActive);

        var totalCount = await query.CountAsync();

        var sortBy = pagination.SortBy != null ? pagination.SortBy.ToLower() : string.Empty;
        var desc = pagination.SortDescending;

        if (sortBy == "rating")
            query = desc ? query.OrderByDescending(w => w.AverageRating) : query.OrderBy(w => w.AverageRating);
        else if (sortBy == "views")
            query = desc ? query.OrderByDescending(w => w.ViewCount) : query.OrderBy(w => w.ViewCount);
        else if (sortBy == "name")
            query = desc ? query.OrderByDescending(w => w.Name) : query.OrderBy(w => w.Name);
        else
            query = query.OrderByDescending(w => w.CreatedAt);

        var items = await query
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        return new PagedResult<Workout>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize
        };
    }

    public async Task<IEnumerable<Workout>> GetTopWorkoutsAsync(int count) =>
        await _dbSet.OrderByDescending(w => w.ViewCount).Take(count).ToListAsync();

    public async Task IncrementViewCountAsync(Guid workoutId)
    {
        await _dbSet
            .Where(w => w.Id == workoutId)
            .ExecuteUpdateAsync(s => s.SetProperty(w => w.ViewCount, w => w.ViewCount + 1));
    }
}

public class ExerciseRepository : GenericRepository<Exercise>, IExerciseRepository
{
    public ExerciseRepository(AppDbContext context) : base(context) { }

    public async Task<PagedResult<Exercise>> GetPagedAsync(
        PaginationParams pagination,
        Guid? categoryId = null,
        string? muscleGroup = null)
    {
        var query = _dbSet.Include(e => e.Category).Where(e => e.IsActive).AsQueryable();

        var search = pagination.Search;
        if (!string.IsNullOrEmpty(search))
            query = query.Where(e => e.Name.Contains(search));

        if (categoryId.HasValue)
        {
            var cVal = categoryId.Value;
            query = query.Where(e => e.CategoryId == cVal);
        }

        // Compare enum value directly
        if (!string.IsNullOrEmpty(muscleGroup) && Enum.TryParse<MuscleGroup>(muscleGroup, true, out var mg))
        {
            query = query.Where(e => e.PrimaryMuscleGroup == mg);
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(e => e.Name)
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        return new PagedResult<Exercise>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize
        };
    }
}

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Category>> GetActiveCategoriesAsync() =>
        await _dbSet
            .Include(c => c.Workouts)
            .Include(c => c.Exercises)
            .Where(c => c.IsActive)
            .OrderBy(c => c.SortOrder)
            .ToListAsync();

    public async Task<Category?> GetByNameAsync(string name) =>
        await _dbSet.FirstOrDefaultAsync(c => c.Name == name);
}

public class WorkoutLogRepository : GenericRepository<WorkoutLog>, IWorkoutLogRepository
{
    public WorkoutLogRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<WorkoutLog>> GetUserLogsAsync(Guid userId, int count = 10) =>
        await _dbSet
            .Include(wl => wl.Workout)
            .Where(wl => wl.UserId == userId)
            .OrderByDescending(wl => wl.StartedAt)
            .Take(count)
            .ToListAsync();

    public async Task<PagedResult<WorkoutLog>> GetPagedUserLogsAsync(Guid userId, PaginationParams pagination)
    {
        var query = _dbSet.Include(wl => wl.Workout).Where(wl => wl.UserId == userId);
        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(wl => wl.StartedAt)
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        return new PagedResult<WorkoutLog>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize
        };
    }

    public async Task<WorkoutLog?> GetWithExerciseLogsAsync(Guid id) =>
        await _dbSet
            .Include(wl => wl.Workout)
            .Include(wl => wl.ExerciseLogs)
                .ThenInclude(el => el.Exercise)
            .FirstOrDefaultAsync(wl => wl.Id == id);
}

public class SubscriptionRepository : GenericRepository<UserSubscription>, ISubscriptionRepository
{
    public SubscriptionRepository(AppDbContext context) : base(context) { }

    public async Task<UserSubscription?> GetActiveSubscriptionAsync(Guid userId)
    {
        var now = DateTime.UtcNow;
        var activeStatus = SubscriptionStatus.Active;
        return await _dbSet
            .Include(s => s.Plan)
            .Where(s => s.UserId == userId && s.Status == activeStatus && s.EndDate > now)
            .OrderByDescending(s => s.EndDate)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<SubscriptionPlanDetails>> GetActivePlansAsync() =>
        await _context.SubscriptionPlans
            .Where(p => p.IsActive)
            .OrderBy(p => p.Price)
            .ToListAsync();

    public async Task<SubscriptionPlanDetails?> GetPlanByIdAsync(Guid planId) =>
        await _context.SubscriptionPlans.FindAsync(planId);
}

public class NotificationRepository : GenericRepository<Notification>, INotificationRepository
{
    public NotificationRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Notification>> GetUserNotificationsAsync(Guid userId, int count = 20) =>
        await _dbSet
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Take(count)
            .ToListAsync();

    public async Task MarkAllAsReadAsync(Guid userId)
    {
        var now = DateTime.UtcNow;
        await _dbSet
            .Where(n => n.UserId == userId && !n.IsRead)
            .ExecuteUpdateAsync(s => s
                .SetProperty(n => n.IsRead, true)
                .SetProperty(n => n.ReadAt, now));
    }

    public async Task<int> GetUnreadCountAsync(Guid userId) =>
        await _dbSet.CountAsync(n => n.UserId == userId && !n.IsRead);
}

public class UserProgressRepository : GenericRepository<UserProgress>, IUserProgressRepository
{
    public UserProgressRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<UserProgress>> GetUserProgressAsync(Guid userId, int count = 20) =>
        await _dbSet
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.RecordedAt)
            .Take(count)
            .ToListAsync();
}

public class FavoriteWorkoutRepository : GenericRepository<FavoriteWorkout>, IFavoriteWorkoutRepository
{
    public FavoriteWorkoutRepository(AppDbContext context) : base(context) { }

    public async Task<bool> IsFavoriteAsync(Guid userId, Guid workoutId) =>
        await _dbSet.AnyAsync(f => f.UserId == userId && f.WorkoutId == workoutId);

    public async Task<IEnumerable<FavoriteWorkout>> GetUserFavoritesAsync(Guid userId) =>
        await _dbSet
            .Include(f => f.Workout)
                .ThenInclude(w => w.Category)
            .Where(f => f.UserId == userId)
            .ToListAsync();

    public async Task RemoveAsync(Guid userId, Guid workoutId)
    {
        var favorite = await _dbSet
            .FirstOrDefaultAsync(f => f.UserId == userId && f.WorkoutId == workoutId);
        if (favorite != null)
            _dbSet.Remove(favorite);
    }
}

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IDbContextTransaction? _transaction;

    public IUserRepository Users { get; }
    public IWorkoutRepository Workouts { get; }
    public IExerciseRepository Exercises { get; }
    public ICategoryRepository Categories { get; }
    public IWorkoutLogRepository WorkoutLogs { get; }
    public ISubscriptionRepository Subscriptions { get; }
    public INotificationRepository Notifications { get; }
    public IUserProgressRepository UserProgress { get; }
    public IFavoriteWorkoutRepository FavoriteWorkouts { get; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Users = new UserRepository(context);
        Workouts = new WorkoutRepository(context);
        Exercises = new ExerciseRepository(context);
        Categories = new CategoryRepository(context);
        WorkoutLogs = new WorkoutLogRepository(context);
        Subscriptions = new SubscriptionRepository(context);
        Notifications = new NotificationRepository(context);
        UserProgress = new UserProgressRepository(context);
        FavoriteWorkouts = new FavoriteWorkoutRepository(context);
    }

    public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();
    public async Task BeginTransactionAsync() => _transaction = await _context.Database.BeginTransactionAsync();
    public async Task CommitTransactionAsync() { if (_transaction != null) await _transaction.CommitAsync(); }
    public async Task RollbackTransactionAsync() { if (_transaction != null) await _transaction.RollbackAsync(); }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
