using AutoMapper;
using BenFitness.Domain.Entities;
using BenFitness.Application.DTOs.Auth;
using BenFitness.Application.DTOs.User;
using BenFitness.Application.DTOs.Workout;
using BenFitness.Application.DTOs.Exercise;
using BenFitness.Application.DTOs.Category;
using BenFitness.Application.DTOs.Subscription;
using BenFitness.Application.DTOs.Common;
using System.Text.Json;

namespace BenFitness.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // ── User ────────────────────────────────────────────────────────────
        CreateMap<User, UserAuthInfoDto>()
            .ForMember(d => d.Role, o => o.MapFrom(s => s.Role.ToString()));

        CreateMap<User, UserProfileDto>()
            .ForMember(d => d.Gender, o => o.MapFrom(s => MapGender(s)))
            .ForMember(d => d.FitnessLevel, o => o.MapFrom(s => s.FitnessLevel.ToString()))
            .ForMember(d => d.FitnessGoal, o => o.MapFrom(s => MapGoal(s)))
            .ForMember(d => d.Role, o => o.MapFrom(s => s.Role.ToString()));

        CreateMap<User, UserListDto>()
            .ForMember(d => d.FullName, o => o.MapFrom(s => MapFullName(s)))
            .ForMember(d => d.Role, o => o.MapFrom(s => s.Role.ToString()))
            .ForMember(d => d.FitnessLevel, o => o.MapFrom(s => s.FitnessLevel.ToString()))
            .ForMember(d => d.ActiveSubscription, o => o.Ignore());

        CreateMap<UpdateProfileRequestDto, User>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Email, o => o.Ignore())
            .ForMember(d => d.PasswordHash, o => o.Ignore())
            .ForMember(d => d.Role, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore());

        // ── Category ────────────────────────────────────────────────────────
        CreateMap<Category, CategoryDto>()
            .ForMember(d => d.WorkoutCount, o => o.MapFrom(s => CountActiveWorkouts(s)))
            .ForMember(d => d.ExerciseCount, o => o.MapFrom(s => CountActiveExercises(s)));

        CreateMap<CreateCategoryDto, Category>();
        CreateMap<UpdateCategoryDto, Category>();

        // ── Exercise ────────────────────────────────────────────────────────
        CreateMap<Exercise, ExerciseDto>()
            .ForMember(d => d.PrimaryMuscleGroup, o => o.MapFrom(s => s.PrimaryMuscleGroup.ToString()))
            .ForMember(d => d.DifficultyLevel, o => o.MapFrom(s => s.DifficultyLevel.ToString()))
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => MapCategoryName(s)))
            .ForMember(d => d.SecondaryMuscleGroups, o => o.MapFrom(s => DeserializeList(s.SecondaryMuscleGroups)));

        CreateMap<CreateExerciseDto, Exercise>()
            .ForMember(d => d.SecondaryMuscleGroups, o => o.MapFrom(s => SerializeMuscleGroups(s.SecondaryMuscleGroups)));

        CreateMap<UpdateExerciseDto, Exercise>()
            .ForMember(d => d.SecondaryMuscleGroups, o => o.MapFrom(s => SerializeMuscleGroups(s.SecondaryMuscleGroups)));

        // ── Workout ─────────────────────────────────────────────────────────
        CreateMap<Workout, WorkoutDto>()
            .ForMember(d => d.Type, o => o.MapFrom(s => s.Type.ToString()))
            .ForMember(d => d.DifficultyLevel, o => o.MapFrom(s => s.DifficultyLevel.ToString()))
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => MapWorkoutCategoryName(s)))
            .ForMember(d => d.Tags, o => o.MapFrom(s => DeserializeList(s.Tags)))
            .ForMember(d => d.Exercises, o => o.MapFrom(s => MapWorkoutExercises(s)));

        CreateMap<WorkoutExercise, WorkoutExerciseDto>()
            .ForMember(d => d.ExerciseName, o => o.MapFrom(s => s.Exercise.Name))
            .ForMember(d => d.ExerciseImageUrl, o => o.MapFrom(s => s.Exercise.ImageUrl));

        CreateMap<CreateWorkoutDto, Workout>()
            .ForMember(d => d.Tags, o => o.MapFrom(s => SerializeTags(s.Tags)))
            .ForMember(d => d.WorkoutExercises, o => o.Ignore());

        // ── WorkoutLog ──────────────────────────────────────────────────────
        CreateMap<WorkoutLog, WorkoutLogResponseDto>()
            .ForMember(d => d.WorkoutName, o => o.MapFrom(s => s.Workout.Name));

        // ── Subscription ────────────────────────────────────────────────────
        CreateMap<SubscriptionPlanDetails, SubscriptionPlanDto>()
            .ForMember(d => d.Plan, o => o.MapFrom(s => s.Plan.ToString()))
            .ForMember(d => d.Features, o => o.MapFrom(s => DeserializeList(s.Features)));

        CreateMap<CreateSubscriptionPlanDto, SubscriptionPlanDetails>()
            .ForMember(d => d.Features, o => o.MapFrom(s => SerializeFeatures(s.Features)));

        CreateMap<UserSubscription, UserSubscriptionDto>()
            .ForMember(d => d.PlanName, o => o.MapFrom(s => s.Plan.Name))
            .ForMember(d => d.Plan, o => o.MapFrom(s => s.Plan.Plan.ToString()))
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.DaysRemaining, o => o.MapFrom(s => CalcDaysRemaining(s)));

        // ── Notification ────────────────────────────────────────────────────
        CreateMap<Notification, NotificationDto>()
            .ForMember(d => d.Type, o => o.MapFrom(s => s.Type.ToString()));

        // ── UserProgress ────────────────────────────────────────────────────
        CreateMap<UserProgress, UserProgressDto>();
        CreateMap<CreateUserProgressDto, UserProgress>();
    }

    // ── Static helpers — called by value, NOT passed as expression trees ────

    private static string MapFullName(User s) => s.FirstName + " " + s.LastName;
    private static string? MapGender(User s) => s.Gender.HasValue ? s.Gender.Value.ToString() : null;
    private static string? MapGoal(User s) => s.FitnessGoal.HasValue ? s.FitnessGoal.Value.ToString() : null;
    private static string? MapCategoryName(Exercise s) => s.Category != null ? s.Category.Name : null;
    private static string? MapWorkoutCategoryName(Workout s) => s.Category != null ? s.Category.Name : null;

    private static int CountActiveWorkouts(Category s) => s.Workouts.Count(w => !w.IsDeleted);
    private static int CountActiveExercises(Category s) => s.Exercises.Count(e => !e.IsDeleted);

    private static List<WorkoutExerciseDto> MapWorkoutExercises(Workout s)
    {
        return s.WorkoutExercises
            .OrderBy(we => we.OrderIndex)
            .Select(we => new WorkoutExerciseDto
            {
                ExerciseId = we.ExerciseId,
                ExerciseName = we.Exercise?.Name ?? string.Empty,
                ExerciseImageUrl = we.Exercise?.ImageUrl,
                OrderIndex = we.OrderIndex,
                Sets = we.Sets,
                Reps = we.Reps,
                DurationSeconds = we.DurationSeconds,
                Weight = we.Weight,
                RestSeconds = we.RestSeconds,
                Notes = we.Notes
            })
            .ToList();
    }

    private static List<string> DeserializeList(string? json)
    {
        if (string.IsNullOrEmpty(json)) return new List<string>();
        try { return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>(); }
        catch { return new List<string>(); }
    }

    private static string? SerializeMuscleGroups(List<Domain.Enums.MuscleGroup> groups)
    {
        if (groups == null || groups.Count == 0) return null;
        return JsonSerializer.Serialize(groups.Select(m => m.ToString()).ToList());
    }

    private static string? SerializeTags(List<string> tags)
    {
        if (tags == null || tags.Count == 0) return null;
        return JsonSerializer.Serialize(tags);
    }

    private static string? SerializeFeatures(List<string> features)
    {
        if (features == null || features.Count == 0) return null;
        return JsonSerializer.Serialize(features);
    }

    private static int CalcDaysRemaining(UserSubscription s)
    {
        if (s.Status != Domain.Enums.SubscriptionStatus.Active) return 0;
        var days = (int)(s.EndDate - DateTime.UtcNow).TotalDays;
        return days < 0 ? 0 : days;
    }
}
