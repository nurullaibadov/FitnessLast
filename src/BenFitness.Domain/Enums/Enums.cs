namespace BenFitness.Domain.Enums;

public enum UserRole
{
    User = 1,
    Admin = 2,
    SuperAdmin = 3
}

public enum Gender
{
    Male = 1,
    Female = 2,
    Other = 3
}

public enum FitnessLevel
{
    Beginner = 1,
    Intermediate = 2,
    Advanced = 3
}

public enum WorkoutType
{
    Strength = 1,
    Cardio = 2,
    Flexibility = 3,
    HIIT = 4,
    Yoga = 5,
    Pilates = 6,
    CrossFit = 7,
    Custom = 8
}

public enum DifficultyLevel
{
    Easy = 1,
    Medium = 2,
    Hard = 3,
    Expert = 4
}

public enum MuscleGroup
{
    Chest = 1,
    Back = 2,
    Shoulders = 3,
    Arms = 4,
    Core = 5,
    Legs = 6,
    Glutes = 7,
    FullBody = 8
}

public enum SubscriptionPlan
{
    Free = 1,
    Basic = 2,
    Premium = 3,
    Elite = 4
}

public enum SubscriptionStatus
{
    Active = 1,
    Expired = 2,
    Cancelled = 3,
    Pending = 4
}

public enum NotificationType
{
    WorkoutReminder = 1,
    SubscriptionExpiry = 2,
    NewContent = 3,
    Achievement = 4,
    General = 5
}

public enum GoalType
{
    WeightLoss = 1,
    MuscleGain = 2,
    Endurance = 3,
    Flexibility = 4,
    GeneralFitness = 5
}
