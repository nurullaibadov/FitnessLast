using AutoMapper;
using BenFitness.Application.DTOs.Common;
using BenFitness.Application.DTOs.User;
using BenFitness.Application.DTOs.Workout;
using BenFitness.Application.Interfaces.Repositories;
using BenFitness.Application.Interfaces.Services;
using BenFitness.Domain.Entities;
using BCrypt.Net;

namespace BenFitness.Application.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly IFileService _fileService;

    public UserService(IUnitOfWork uow, IMapper mapper, IFileService fileService)
    {
        _uow = uow;
        _mapper = mapper;
        _fileService = fileService;
    }

    public async Task<UserProfileDto> GetProfileAsync(Guid userId)
    {
        var user = await _uow.Users.GetByIdAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");
        return _mapper.Map<UserProfileDto>(user);
    }

    public async Task<UserProfileDto> UpdateProfileAsync(Guid userId, UpdateProfileRequestDto dto)
    {
        var user = await _uow.Users.GetByIdAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");

        user.FirstName = dto.FirstName.Trim();
        user.LastName = dto.LastName.Trim();
        user.PhoneNumber = dto.PhoneNumber;
        user.DateOfBirth = dto.DateOfBirth;
        user.Gender = dto.Gender;
        user.Height = dto.Height;
        user.Weight = dto.Weight;
        if (dto.FitnessLevel.HasValue) user.FitnessLevel = dto.FitnessLevel.Value;
        user.FitnessGoal = dto.FitnessGoal;

        await _uow.Users.UpdateAsync(user);
        await _uow.SaveChangesAsync();
        return _mapper.Map<UserProfileDto>(user);
    }

    public async Task<string> UploadProfileImageAsync(Guid userId, Stream imageStream, string fileName)
    {
        var user = await _uow.Users.GetByIdAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");

        if (!string.IsNullOrEmpty(user.ProfileImageUrl))
            await _fileService.DeleteFileAsync(user.ProfileImageUrl);

        var imageUrl = await _fileService.UploadImageAsync(imageStream, fileName, "profiles");
        user.ProfileImageUrl = imageUrl;
        await _uow.Users.UpdateAsync(user);
        await _uow.SaveChangesAsync();
        return imageUrl;
    }

    public async Task<UserStatsDto> GetUserStatsAsync(Guid userId)
    {
        var logs = await _uow.WorkoutLogs.GetUserLogsAsync(userId, 1000);
        var completedLogs = logs.Where(l => l.IsCompleted).ToList();
        var now = DateTime.UtcNow;

        return new UserStatsDto
        {
            TotalWorkoutsCompleted = completedLogs.Count,
            TotalMinutesWorkedOut = completedLogs.Sum(l => l.DurationMinutes),
            TotalCaloriesBurned = completedLogs.Sum(l => l.CaloriesBurned ?? 0),
            WorkoutsThisWeek = completedLogs.Count(l => l.StartedAt >= now.AddDays(-7)),
            WorkoutsThisMonth = completedLogs.Count(l => l.StartedAt >= now.AddDays(-30)),
            AverageWorkoutDuration = completedLogs.Count > 0 ? completedLogs.Average(l => l.DurationMinutes) : 0,
            CurrentStreak = CalculateCurrentStreak(completedLogs),
            LongestStreak = CalculateLongestStreak(completedLogs)
        };
    }

    public async Task<PagedResult<UserListDto>> GetAllUsersAsync(PaginationParams pagination)
    {
        var pagedUsers = await _uow.Users.GetPagedAsync(pagination);
        var dtos = _mapper.Map<List<UserListDto>>(pagedUsers.Items);
        return new PagedResult<UserListDto>
        {
            Items = dtos,
            TotalCount = pagedUsers.TotalCount,
            PageNumber = pagedUsers.PageNumber,
            PageSize = pagedUsers.PageSize
        };
    }

    public async Task<UserProfileDto> GetUserByIdAsync(Guid userId)
    {
        var user = await _uow.Users.GetByIdAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");
        return _mapper.Map<UserProfileDto>(user);
    }

    public async Task<UserProfileDto> AdminCreateUserAsync(AdminCreateUserDto dto)
    {
        var existing = await _uow.Users.GetByEmailAsync(dto.Email.ToLower());
        if (existing != null) throw new InvalidOperationException("Email already in use.");

        var user = new User
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Email = dto.Email.ToLower().Trim(),
            PhoneNumber = dto.PhoneNumber,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = dto.Role,
            IsEmailVerified = true,
            IsActive = true
        };

        await _uow.Users.AddAsync(user);
        await _uow.SaveChangesAsync();
        return _mapper.Map<UserProfileDto>(user);
    }

    public async Task<UserProfileDto> AdminUpdateUserAsync(Guid userId, AdminUpdateUserDto dto)
    {
        var user = await _uow.Users.GetByIdAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");

        user.FirstName = dto.FirstName;
        user.LastName = dto.LastName;
        user.PhoneNumber = dto.PhoneNumber;
        user.Role = dto.Role;
        user.IsActive = dto.IsActive;

        await _uow.Users.UpdateAsync(user);
        await _uow.SaveChangesAsync();
        return _mapper.Map<UserProfileDto>(user);
    }

    public async Task DeleteUserAsync(Guid userId)
    {
        var user = await _uow.Users.GetByIdAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");
        user.IsDeleted = true;
        user.DeletedAt = DateTime.UtcNow;
        await _uow.Users.UpdateAsync(user);
        await _uow.SaveChangesAsync();
    }

    public async Task ToggleUserActiveAsync(Guid userId)
    {
        var user = await _uow.Users.GetByIdAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");
        user.IsActive = !user.IsActive;
        await _uow.Users.UpdateAsync(user);
        await _uow.SaveChangesAsync();
    }

    private static int CalculateCurrentStreak(List<WorkoutLog> logs)
    {
        if (!logs.Any()) return 0;
        var dates = logs.Select(l => l.StartedAt.Date).Distinct().OrderByDescending(d => d).ToList();
        var streak = 0;
        var current = DateTime.UtcNow.Date;
        foreach (var date in dates)
        {
            if (date == current || date == current.AddDays(-1)) { streak++; current = date; }
            else break;
        }
        return streak;
    }

    private static int CalculateLongestStreak(List<WorkoutLog> logs)
    {
        if (!logs.Any()) return 0;
        var dates = logs.Select(l => l.StartedAt.Date).Distinct().OrderBy(d => d).ToList();
        var longest = 1; var current = 1;
        for (int i = 1; i < dates.Count; i++)
        {
            if ((dates[i] - dates[i - 1]).Days == 1) { current++; longest = Math.Max(longest, current); }
            else current = 1;
        }
        return longest;
    }
}

public class WorkoutService : IWorkoutService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public WorkoutService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<WorkoutDto> GetByIdAsync(Guid id, Guid? userId = null)
    {
        var workout = await _uow.Workouts.GetWithExercisesAsync(id)
            ?? throw new KeyNotFoundException("Workout not found.");

        await _uow.Workouts.IncrementViewCountAsync(id);
        return _mapper.Map<WorkoutDto>(workout);
    }

    public async Task<PagedResult<WorkoutDto>> GetAllAsync(PaginationParams pagination, bool? isPremium = null, Guid? categoryId = null, string? type = null)
    {
        var paged = await _uow.Workouts.GetPagedAsync(pagination, isPremium, categoryId, type);
        return new PagedResult<WorkoutDto>
        {
            Items = _mapper.Map<List<WorkoutDto>>(paged.Items),
            TotalCount = paged.TotalCount,
            PageNumber = paged.PageNumber,
            PageSize = paged.PageSize
        };
    }

    public async Task<WorkoutDto> CreateAsync(CreateWorkoutDto dto, Guid adminId)
    {
        var workout = _mapper.Map<Workout>(dto);
        workout.CreatedByAdminId = adminId;

        foreach (var ex in dto.Exercises)
        {
            workout.WorkoutExercises.Add(new WorkoutExercise
            {
                ExerciseId = ex.ExerciseId,
                OrderIndex = ex.OrderIndex,
                Sets = ex.Sets,
                Reps = ex.Reps,
                DurationSeconds = ex.DurationSeconds,
                Weight = ex.Weight,
                RestSeconds = ex.RestSeconds,
                Notes = ex.Notes
            });
        }

        await _uow.Workouts.AddAsync(workout);
        await _uow.SaveChangesAsync();

        return await GetByIdAsync(workout.Id);
    }

    public async Task<WorkoutDto> UpdateAsync(Guid id, UpdateWorkoutDto dto)
    {
        var workout = await _uow.Workouts.GetWithExercisesAsync(id)
            ?? throw new KeyNotFoundException("Workout not found.");

        workout.Name = dto.Name;
        workout.Description = dto.Description;
        workout.ImageUrl = dto.ImageUrl;
        workout.VideoUrl = dto.VideoUrl;
        workout.Type = dto.Type;
        workout.DifficultyLevel = dto.DifficultyLevel;
        workout.DurationMinutes = dto.DurationMinutes;
        workout.EstimatedCalories = dto.EstimatedCalories;
        workout.IsPremium = dto.IsPremium;
        workout.CategoryId = dto.CategoryId;
        workout.IsPublished = dto.IsPublished;
        workout.Tags = dto.Tags.Count > 0 ? System.Text.Json.JsonSerializer.Serialize(dto.Tags) : null;

        // Update exercises - clear and re-add
        workout.WorkoutExercises.Clear();
        foreach (var ex in dto.Exercises)
        {
            workout.WorkoutExercises.Add(new WorkoutExercise
            {
                ExerciseId = ex.ExerciseId,
                OrderIndex = ex.OrderIndex,
                Sets = ex.Sets,
                Reps = ex.Reps,
                DurationSeconds = ex.DurationSeconds,
                Weight = ex.Weight,
                RestSeconds = ex.RestSeconds,
                Notes = ex.Notes
            });
        }

        await _uow.Workouts.UpdateAsync(workout);
        await _uow.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(Guid id)
    {
        var workout = await _uow.Workouts.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Workout not found.");
        workout.IsDeleted = true;
        workout.DeletedAt = DateTime.UtcNow;
        await _uow.Workouts.UpdateAsync(workout);
        await _uow.SaveChangesAsync();
    }

    public async Task PublishAsync(Guid id)
    {
        var workout = await _uow.Workouts.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Workout not found.");
        workout.IsPublished = true;
        await _uow.Workouts.UpdateAsync(workout);
        await _uow.SaveChangesAsync();
    }

    public async Task UnpublishAsync(Guid id)
    {
        var workout = await _uow.Workouts.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Workout not found.");
        workout.IsPublished = false;
        await _uow.Workouts.UpdateAsync(workout);
        await _uow.SaveChangesAsync();
    }

    public async Task<WorkoutLogResponseDto> LogWorkoutAsync(Guid userId, WorkoutLogRequestDto dto)
    {
        var log = new WorkoutLog
        {
            UserId = userId,
            WorkoutId = dto.WorkoutId,
            StartedAt = dto.StartedAt,
            FinishedAt = dto.FinishedAt,
            DurationMinutes = dto.DurationMinutes,
            CaloriesBurned = dto.CaloriesBurned,
            UserRating = dto.UserRating,
            Notes = dto.Notes,
            IsCompleted = dto.FinishedAt.HasValue
        };

        foreach (var el in dto.ExerciseLogs)
        {
            log.ExerciseLogs.Add(new ExerciseLog
            {
                ExerciseId = el.ExerciseId,
                SetNumber = el.SetNumber,
                Reps = el.Reps,
                Weight = el.Weight,
                DurationSeconds = el.DurationSeconds,
                Notes = el.Notes
            });
        }

        // Update workout rating if provided
        if (dto.UserRating.HasValue)
        {
            var workout = await _uow.Workouts.GetByIdAsync(dto.WorkoutId);
            if (workout != null)
            {
                workout.AverageRating = ((workout.AverageRating * workout.RatingCount) + dto.UserRating.Value) / (workout.RatingCount + 1);
                workout.RatingCount++;
                await _uow.Workouts.UpdateAsync(workout);
            }
        }

        await _uow.WorkoutLogs.AddAsync(log);
        await _uow.SaveChangesAsync();

        var savedLog = await _uow.WorkoutLogs.GetWithExerciseLogsAsync(log.Id);
        return _mapper.Map<WorkoutLogResponseDto>(savedLog);
    }

    public async Task<PagedResult<WorkoutLogResponseDto>> GetUserLogsAsync(Guid userId, PaginationParams pagination)
    {
        var paged = await _uow.WorkoutLogs.GetPagedUserLogsAsync(userId, pagination);
        return new PagedResult<WorkoutLogResponseDto>
        {
            Items = _mapper.Map<List<WorkoutLogResponseDto>>(paged.Items),
            TotalCount = paged.TotalCount,
            PageNumber = paged.PageNumber,
            PageSize = paged.PageSize
        };
    }

    public async Task ToggleFavoriteAsync(Guid userId, Guid workoutId)
    {
        var isFavorite = await _uow.FavoriteWorkouts.IsFavoriteAsync(userId, workoutId);
        if (isFavorite)
            await _uow.FavoriteWorkouts.RemoveAsync(userId, workoutId);
        else
            await _uow.FavoriteWorkouts.AddAsync(new FavoriteWorkout { UserId = userId, WorkoutId = workoutId });

        await _uow.SaveChangesAsync();
    }

    public async Task<PagedResult<WorkoutDto>> GetFavoritesAsync(Guid userId, PaginationParams pagination)
    {
        var favorites = await _uow.FavoriteWorkouts.GetUserFavoritesAsync(userId);
        var workouts = favorites.Select(f => f.Workout).ToList();
        var total = workouts.Count;
        var paged = workouts.Skip((pagination.PageNumber - 1) * pagination.PageSize).Take(pagination.PageSize).ToList();

        return new PagedResult<WorkoutDto>
        {
            Items = _mapper.Map<List<WorkoutDto>>(paged),
            TotalCount = total,
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize
        };
    }
}
