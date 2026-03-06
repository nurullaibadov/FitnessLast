namespace BenFitness.Application.DTOs.Dashboard;

public class AdminDashboardDto
{
    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
    public int NewUsersToday { get; set; }
    public int NewUsersThisWeek { get; set; }
    public int NewUsersThisMonth { get; set; }
    public int TotalWorkouts { get; set; }
    public int TotalExercises { get; set; }
    public int TotalCategories { get; set; }
    public int ActiveSubscriptions { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal RevenueThisMonth { get; set; }
    public List<RevenueChartDto> RevenueChart { get; set; } = new();
    public List<UserGrowthDto> UserGrowthChart { get; set; } = new();
    public List<TopWorkoutDto> TopWorkouts { get; set; } = new();
    public List<RecentUserDto> RecentUsers { get; set; } = new();
}

public class RevenueChartDto
{
    public string Month { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}

public class UserGrowthDto
{
    public string Date { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class TopWorkoutDto
{
    public string Name { get; set; } = string.Empty;
    public int ViewCount { get; set; }
    public double AverageRating { get; set; }
}

public class RecentUserDto
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; }
}
