using BenFitness.Domain.Common;
using BenFitness.Domain.Enums;

namespace BenFitness.Domain.Entities;

public class SubscriptionPlanDetails : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public SubscriptionPlan Plan { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; } = "USD";
    public int DurationDays { get; set; }
    public bool AllowPremiumWorkouts { get; set; } = false;
    public int? MaxWorkoutsPerMonth { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Features { get; set; } // JSON array

    // Navigation Properties
    public ICollection<UserSubscription> UserSubscriptions { get; set; } = new List<UserSubscription>();
}

public class UserSubscription : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid PlanId { get; set; }
    public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Active;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal AmountPaid { get; set; }
    public string? PaymentReference { get; set; }
    public bool AutoRenew { get; set; } = false;
    public DateTime? CancelledAt { get; set; }
    public string? CancellationReason { get; set; }

    // Navigation Properties
    public User User { get; set; } = null!;
    public SubscriptionPlanDetails Plan { get; set; } = null!;
}

public class Notification : BaseEntity
{
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public bool IsRead { get; set; } = false;
    public DateTime? ReadAt { get; set; }
    public string? ActionUrl { get; set; }
    public string? ImageUrl { get; set; }

    // Navigation Properties
    public User User { get; set; } = null!;
}

public class UserProgress : BaseEntity
{
    public Guid UserId { get; set; }
    public double? Weight { get; set; }
    public double? BodyFatPercentage { get; set; }
    public double? MuscleMassKg { get; set; }
    public double? ChestCm { get; set; }
    public double? WaistCm { get; set; }
    public double? HipsCm { get; set; }
    public double? ArmCm { get; set; }
    public double? ThighCm { get; set; }
    public string? PhotoUrl { get; set; }
    public string? Notes { get; set; }
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public User User { get; set; } = null!;
}
