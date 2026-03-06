using BenFitness.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace BenFitness.Application.DTOs.Subscription;

public class SubscriptionPlanDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Plan { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; } = string.Empty;
    public int DurationDays { get; set; }
    public bool AllowPremiumWorkouts { get; set; }
    public int? MaxWorkoutsPerMonth { get; set; }
    public List<string> Features { get; set; } = new();
    public bool IsActive { get; set; }
}

public class CreateSubscriptionPlanDto
{
    [Required] public string Name { get; set; } = string.Empty;
    [Required] public SubscriptionPlan Plan { get; set; }
    public string? Description { get; set; }
    [Required, Range(0, 99999)] public decimal Price { get; set; }
    public string Currency { get; set; } = "USD";
    [Required, Range(1, 3650)] public int DurationDays { get; set; }
    public bool AllowPremiumWorkouts { get; set; } = false;
    public int? MaxWorkoutsPerMonth { get; set; }
    public List<string> Features { get; set; } = new();
}

public class UserSubscriptionDto
{
    public Guid Id { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public string Plan { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal AmountPaid { get; set; }
    public bool AutoRenew { get; set; }
    public int DaysRemaining { get; set; }
}

public class PurchaseSubscriptionDto
{
    [Required] public Guid PlanId { get; set; }
    public string? PaymentReference { get; set; }
    public bool AutoRenew { get; set; } = false;
}
