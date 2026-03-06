using AutoMapper;
using BenFitness.Application.DTOs.Category;
using BenFitness.Application.DTOs.Common;
using BenFitness.Application.DTOs.Dashboard;
using BenFitness.Application.DTOs.Exercise;
using BenFitness.Application.DTOs.Subscription;
using BenFitness.Application.Interfaces.Repositories;
using BenFitness.Application.Interfaces.Services;
using BenFitness.Domain.Entities;
using BenFitness.Domain.Enums;

namespace BenFitness.Application.Services;

public class ExerciseService : IExerciseService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public ExerciseService(IUnitOfWork uow, IMapper mapper) { _uow = uow; _mapper = mapper; }

    public async Task<ExerciseDto> GetByIdAsync(Guid id)
    {
        var exercise = await _uow.Exercises.GetByIdAsync(id) ?? throw new KeyNotFoundException("Exercise not found.");
        return _mapper.Map<ExerciseDto>(exercise);
    }

    public async Task<PagedResult<ExerciseDto>> GetAllAsync(PaginationParams pagination, Guid? categoryId = null, string? muscleGroup = null)
    {
        var paged = await _uow.Exercises.GetPagedAsync(pagination, categoryId, muscleGroup);
        return new PagedResult<ExerciseDto>
        {
            Items = _mapper.Map<List<ExerciseDto>>(paged.Items),
            TotalCount = paged.TotalCount,
            PageNumber = paged.PageNumber,
            PageSize = paged.PageSize
        };
    }

    public async Task<ExerciseDto> CreateAsync(CreateExerciseDto dto, Guid adminId)
    {
        var exercise = _mapper.Map<Exercise>(dto);
        exercise.CreatedByAdminId = adminId;
        await _uow.Exercises.AddAsync(exercise);
        await _uow.SaveChangesAsync();
        return _mapper.Map<ExerciseDto>(exercise);
    }

    public async Task<ExerciseDto> UpdateAsync(Guid id, UpdateExerciseDto dto)
    {
        var exercise = await _uow.Exercises.GetByIdAsync(id) ?? throw new KeyNotFoundException("Exercise not found.");
        _mapper.Map(dto, exercise);
        await _uow.Exercises.UpdateAsync(exercise);
        await _uow.SaveChangesAsync();
        return _mapper.Map<ExerciseDto>(exercise);
    }

    public async Task DeleteAsync(Guid id)
    {
        var exercise = await _uow.Exercises.GetByIdAsync(id) ?? throw new KeyNotFoundException("Exercise not found.");
        exercise.IsDeleted = true;
        await _uow.Exercises.UpdateAsync(exercise);
        await _uow.SaveChangesAsync();
    }
}

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CategoryService(IUnitOfWork uow, IMapper mapper) { _uow = uow; _mapper = mapper; }

    public async Task<IEnumerable<CategoryDto>> GetAllAsync()
    {
        var categories = await _uow.Categories.GetActiveCategoriesAsync();
        return _mapper.Map<IEnumerable<CategoryDto>>(categories);
    }

    public async Task<CategoryDto> GetByIdAsync(Guid id)
    {
        var category = await _uow.Categories.GetByIdAsync(id) ?? throw new KeyNotFoundException("Category not found.");
        return _mapper.Map<CategoryDto>(category);
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
    {
        var existing = await _uow.Categories.GetByNameAsync(dto.Name);
        if (existing != null) throw new InvalidOperationException("Category name already exists.");
        var category = _mapper.Map<Category>(dto);
        await _uow.Categories.AddAsync(category);
        await _uow.SaveChangesAsync();
        return _mapper.Map<CategoryDto>(category);
    }

    public async Task<CategoryDto> UpdateAsync(Guid id, UpdateCategoryDto dto)
    {
        var category = await _uow.Categories.GetByIdAsync(id) ?? throw new KeyNotFoundException("Category not found.");
        _mapper.Map(dto, category);
        await _uow.Categories.UpdateAsync(category);
        await _uow.SaveChangesAsync();
        return _mapper.Map<CategoryDto>(category);
    }

    public async Task DeleteAsync(Guid id)
    {
        var category = await _uow.Categories.GetByIdAsync(id) ?? throw new KeyNotFoundException("Category not found.");
        category.IsDeleted = true;
        await _uow.Categories.UpdateAsync(category);
        await _uow.SaveChangesAsync();
    }
}

public class SubscriptionService : ISubscriptionService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly IEmailService _emailService;

    public SubscriptionService(IUnitOfWork uow, IMapper mapper, IEmailService emailService)
    {
        _uow = uow; _mapper = mapper; _emailService = emailService;
    }

    public async Task<IEnumerable<SubscriptionPlanDto>> GetPlansAsync()
    {
        var plans = await _uow.Subscriptions.GetActivePlansAsync();
        return _mapper.Map<IEnumerable<SubscriptionPlanDto>>(plans);
    }

    public async Task<SubscriptionPlanDto> GetPlanByIdAsync(Guid id)
    {
        var plan = await _uow.Subscriptions.GetPlanByIdAsync(id) ?? throw new KeyNotFoundException("Plan not found.");
        return _mapper.Map<SubscriptionPlanDto>(plan);
    }

    public async Task<SubscriptionPlanDto> CreatePlanAsync(CreateSubscriptionPlanDto dto)
    {
        var plan = _mapper.Map<SubscriptionPlanDetails>(dto);
        await _uow.SaveChangesAsync();
        return _mapper.Map<SubscriptionPlanDto>(plan);
    }

    public async Task<SubscriptionPlanDto> UpdatePlanAsync(Guid id, CreateSubscriptionPlanDto dto)
    {
        var plan = await _uow.Subscriptions.GetPlanByIdAsync(id) ?? throw new KeyNotFoundException("Plan not found.");
        _mapper.Map(dto, plan);
        await _uow.SaveChangesAsync();
        return _mapper.Map<SubscriptionPlanDto>(plan);
    }

    public async Task DeletePlanAsync(Guid id)
    {
        var plan = await _uow.Subscriptions.GetPlanByIdAsync(id) ?? throw new KeyNotFoundException("Plan not found.");
        plan.IsActive = false;
        await _uow.SaveChangesAsync();
    }

    public async Task<UserSubscriptionDto?> GetUserActiveSubscriptionAsync(Guid userId)
    {
        var sub = await _uow.Subscriptions.GetActiveSubscriptionAsync(userId);
        return sub == null ? null : _mapper.Map<UserSubscriptionDto>(sub);
    }

    public async Task<UserSubscriptionDto> PurchaseSubscriptionAsync(Guid userId, PurchaseSubscriptionDto dto)
    {
        var plan = await _uow.Subscriptions.GetPlanByIdAsync(dto.PlanId) ?? throw new KeyNotFoundException("Plan not found.");
        var user = await _uow.Users.GetByIdAsync(userId) ?? throw new KeyNotFoundException("User not found.");

        // Cancel existing active subscription
        var activeSubscription = await _uow.Subscriptions.GetActiveSubscriptionAsync(userId);
        if (activeSubscription != null)
        {
            activeSubscription.Status = SubscriptionStatus.Cancelled;
            activeSubscription.CancelledAt = DateTime.UtcNow;
            await _uow.Subscriptions.UpdateAsync(activeSubscription);
        }

        var subscription = new UserSubscription
        {
            UserId = userId,
            PlanId = dto.PlanId,
            Status = SubscriptionStatus.Active,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddDays(plan.DurationDays),
            AmountPaid = plan.Price,
            PaymentReference = dto.PaymentReference,
            AutoRenew = dto.AutoRenew
        };

        await _uow.Subscriptions.AddAsync(subscription);
        await _uow.SaveChangesAsync();

        _ = _emailService.SendSubscriptionConfirmationAsync(user.Email, user.FirstName, plan.Name, subscription.EndDate);

        var saved = await _uow.Subscriptions.GetActiveSubscriptionAsync(userId);
        return _mapper.Map<UserSubscriptionDto>(saved!);
    }

    public async Task CancelSubscriptionAsync(Guid userId, string? reason = null)
    {
        var sub = await _uow.Subscriptions.GetActiveSubscriptionAsync(userId)
            ?? throw new KeyNotFoundException("No active subscription found.");
        sub.Status = SubscriptionStatus.Cancelled;
        sub.CancelledAt = DateTime.UtcNow;
        sub.CancellationReason = reason;
        await _uow.Subscriptions.UpdateAsync(sub);
        await _uow.SaveChangesAsync();
    }

    public async Task<IEnumerable<UserSubscriptionDto>> GetUserSubscriptionHistoryAsync(Guid userId)
    {
        var user = await _uow.Users.GetWithSubscriptionsAsync(userId);
        return user == null ? new List<UserSubscriptionDto>() : _mapper.Map<IEnumerable<UserSubscriptionDto>>(user.Subscriptions.OrderByDescending(s => s.StartDate));
    }
}

public class NotificationService : INotificationService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public NotificationService(IUnitOfWork uow, IMapper mapper) { _uow = uow; _mapper = mapper; }

    public async Task<IEnumerable<NotificationDto>> GetUserNotificationsAsync(Guid userId)
    {
        var notifications = await _uow.Notifications.GetUserNotificationsAsync(userId);
        return _mapper.Map<IEnumerable<NotificationDto>>(notifications);
    }

    public async Task MarkAsReadAsync(Guid userId, Guid notificationId)
    {
        var notification = await _uow.Notifications.GetByIdAsync(notificationId);
        if (notification == null || notification.UserId != userId) return;
        notification.IsRead = true;
        notification.ReadAt = DateTime.UtcNow;
        await _uow.Notifications.UpdateAsync(notification);
        await _uow.SaveChangesAsync();
    }

    public async Task MarkAllAsReadAsync(Guid userId)
    {
        await _uow.Notifications.MarkAllAsReadAsync(userId);
    }

    public async Task<int> GetUnreadCountAsync(Guid userId) =>
        await _uow.Notifications.GetUnreadCountAsync(userId);

    public async Task SendNotificationAsync(Guid userId, string title, string message, string type)
    {
        if (!Enum.TryParse<NotificationType>(type, out var notifType)) notifType = NotificationType.General;
        var notification = new Notification { UserId = userId, Title = title, Message = message, Type = notifType };
        await _uow.Notifications.AddAsync(notification);
        await _uow.SaveChangesAsync();
    }

    public async Task SendNotificationToAllAsync(string title, string message, string type)
    {
        var users = await _uow.Users.GetAllAsync();
        if (!Enum.TryParse<NotificationType>(type, out var notifType)) notifType = NotificationType.General;
        foreach (var user in users.Where(u => u.IsActive))
            await _uow.Notifications.AddAsync(new Notification { UserId = user.Id, Title = title, Message = message, Type = notifType });
        await _uow.SaveChangesAsync();
    }
}

public class ProgressService : IProgressService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public ProgressService(IUnitOfWork uow, IMapper mapper) { _uow = uow; _mapper = mapper; }

    public async Task<IEnumerable<UserProgressDto>> GetUserProgressAsync(Guid userId)
    {
        var progress = await _uow.UserProgress.GetUserProgressAsync(userId);
        return _mapper.Map<IEnumerable<UserProgressDto>>(progress);
    }

    public async Task<UserProgressDto> AddProgressAsync(Guid userId, CreateUserProgressDto dto)
    {
        var progress = _mapper.Map<UserProgress>(dto);
        progress.UserId = userId;
        await _uow.UserProgress.AddAsync(progress);
        await _uow.SaveChangesAsync();
        return _mapper.Map<UserProgressDto>(progress);
    }

    public async Task DeleteProgressAsync(Guid userId, Guid progressId)
    {
        var progress = await _uow.UserProgress.GetByIdAsync(progressId);
        if (progress == null || progress.UserId != userId) throw new KeyNotFoundException("Progress record not found.");
        await _uow.UserProgress.DeleteAsync(progress);
        await _uow.SaveChangesAsync();
    }
}

public class DashboardService : IDashboardService
{
    private readonly IUnitOfWork _uow;

    public DashboardService(IUnitOfWork uow) { _uow = uow; }

    public async Task<AdminDashboardDto> GetAdminDashboardAsync()
    {
        var now = DateTime.UtcNow;
        var users = await _uow.Users.GetAllAsync();
        var workouts = await _uow.Workouts.GetAllAsync();
        var topWorkouts = await _uow.Workouts.GetTopWorkoutsAsync(5);

        return new AdminDashboardDto
        {
            TotalUsers = await _uow.Users.GetTotalCountAsync(),
            ActiveUsers = users.Count(u => u.IsActive),
            NewUsersToday = await _uow.Users.GetNewUsersCountAsync(now.Date, now),
            NewUsersThisWeek = await _uow.Users.GetNewUsersCountAsync(now.AddDays(-7), now),
            NewUsersThisMonth = await _uow.Users.GetNewUsersCountAsync(now.AddDays(-30), now),
            TotalWorkouts = workouts.Count(),
            RecentUsers = users.OrderByDescending(u => u.CreatedAt).Take(5)
                .Select(u => new RecentUserDto { FullName = $"{u.FirstName} {u.LastName}", Email = u.Email, RegisteredAt = u.CreatedAt }).ToList(),
            TopWorkouts = topWorkouts.Select(w => new TopWorkoutDto { Name = w.Name, ViewCount = w.ViewCount, AverageRating = w.AverageRating }).ToList()
        };
    }
}
