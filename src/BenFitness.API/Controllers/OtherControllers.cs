using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using BenFitness.Application.DTOs.Category;
using BenFitness.Application.DTOs.Common;
using BenFitness.Application.DTOs.Exercise;
using BenFitness.Application.DTOs.Subscription;
using BenFitness.Application.Interfaces.Services;

namespace BenFitness.API.Controllers;

// ─── EXERCISES ─────────────────────────────────────────────────────────
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ExercisesController : ControllerBase
{
    private readonly IExerciseService _exerciseService;
    public ExercisesController(IExerciseService exerciseService) { _exerciseService = exerciseService; }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParams pagination, [FromQuery] Guid? categoryId, [FromQuery] string? muscleGroup)
    {
        var exercises = await _exerciseService.GetAllAsync(pagination, categoryId, muscleGroup);
        return Ok(ApiResponse<PagedResult<ExerciseDto>>.Ok(exercises));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        try { return Ok(ApiResponse<ExerciseDto>.Ok(await _exerciseService.GetByIdAsync(id))); }
        catch (KeyNotFoundException ex) { return NotFound(ApiResponse<object>.Fail(ex.Message)); }
    }

    [HttpPost]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Create([FromBody] CreateExerciseDto dto)
    {
        var adminId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")!.Value);
        var exercise = await _exerciseService.CreateAsync(dto, adminId);
        return Ok(ApiResponse<ExerciseDto>.Ok(exercise, "Exercise created."));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateExerciseDto dto)
    {
        try { return Ok(ApiResponse<ExerciseDto>.Ok(await _exerciseService.UpdateAsync(id, dto), "Exercise updated.")); }
        catch (KeyNotFoundException ex) { return NotFound(ApiResponse<object>.Fail(ex.Message)); }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try { await _exerciseService.DeleteAsync(id); return Ok(ApiResponse<object>.Ok(null, "Exercise deleted.")); }
        catch (KeyNotFoundException ex) { return NotFound(ApiResponse<object>.Fail(ex.Message)); }
    }
}

// ─── CATEGORIES ────────────────────────────────────────────────────────
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;
    public CategoriesController(ICategoryService categoryService) { _categoryService = categoryService; }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categories = await _categoryService.GetAllAsync();
        return Ok(ApiResponse<IEnumerable<CategoryDto>>.Ok(categories));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        try { return Ok(ApiResponse<CategoryDto>.Ok(await _categoryService.GetByIdAsync(id))); }
        catch (KeyNotFoundException ex) { return NotFound(ApiResponse<object>.Fail(ex.Message)); }
    }

    [HttpPost]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Create([FromBody] CreateCategoryDto dto)
    {
        try { return Ok(ApiResponse<CategoryDto>.Ok(await _categoryService.CreateAsync(dto), "Category created.")); }
        catch (InvalidOperationException ex) { return BadRequest(ApiResponse<object>.Fail(ex.Message)); }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCategoryDto dto)
    {
        try { return Ok(ApiResponse<CategoryDto>.Ok(await _categoryService.UpdateAsync(id, dto), "Category updated.")); }
        catch (KeyNotFoundException ex) { return NotFound(ApiResponse<object>.Fail(ex.Message)); }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try { await _categoryService.DeleteAsync(id); return Ok(ApiResponse<object>.Ok(null, "Category deleted.")); }
        catch (KeyNotFoundException ex) { return NotFound(ApiResponse<object>.Fail(ex.Message)); }
    }
}

// ─── SUBSCRIPTIONS ──────────────────────────────────────────────────────
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SubscriptionsController : ControllerBase
{
    private readonly ISubscriptionService _subscriptionService;
    public SubscriptionsController(ISubscriptionService subscriptionService) { _subscriptionService = subscriptionService; }

    [HttpGet("plans")]
    public async Task<IActionResult> GetPlans()
    {
        var plans = await _subscriptionService.GetPlansAsync();
        return Ok(ApiResponse<IEnumerable<SubscriptionPlanDto>>.Ok(plans));
    }

    [HttpGet("plans/{id}")]
    public async Task<IActionResult> GetPlan(Guid id)
    {
        try { return Ok(ApiResponse<SubscriptionPlanDto>.Ok(await _subscriptionService.GetPlanByIdAsync(id))); }
        catch (KeyNotFoundException ex) { return NotFound(ApiResponse<object>.Fail(ex.Message)); }
    }

    [HttpPost("purchase")]
    [Authorize]
    public async Task<IActionResult> Purchase([FromBody] PurchaseSubscriptionDto dto)
    {
        try
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")!.Value);
            var sub = await _subscriptionService.PurchaseSubscriptionAsync(userId, dto);
            return Ok(ApiResponse<UserSubscriptionDto>.Ok(sub, "Subscription activated successfully."));
        }
        catch (KeyNotFoundException ex) { return NotFound(ApiResponse<object>.Fail(ex.Message)); }
    }

    [HttpPost("cancel")]
    [Authorize]
    public async Task<IActionResult> Cancel([FromBody] string? reason = null)
    {
        try
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")!.Value);
            await _subscriptionService.CancelSubscriptionAsync(userId, reason);
            return Ok(ApiResponse<object>.Ok(null, "Subscription cancelled."));
        }
        catch (KeyNotFoundException ex) { return NotFound(ApiResponse<object>.Fail(ex.Message)); }
    }

    // Admin endpoints
    [HttpPost("plans")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> CreatePlan([FromBody] CreateSubscriptionPlanDto dto)
    {
        var plan = await _subscriptionService.CreatePlanAsync(dto);
        return Ok(ApiResponse<SubscriptionPlanDto>.Ok(plan, "Plan created."));
    }

    [HttpPut("plans/{id}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> UpdatePlan(Guid id, [FromBody] CreateSubscriptionPlanDto dto)
    {
        try { return Ok(ApiResponse<SubscriptionPlanDto>.Ok(await _subscriptionService.UpdatePlanAsync(id, dto), "Plan updated.")); }
        catch (KeyNotFoundException ex) { return NotFound(ApiResponse<object>.Fail(ex.Message)); }
    }

    [HttpDelete("plans/{id}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> DeletePlan(Guid id)
    {
        try { await _subscriptionService.DeletePlanAsync(id); return Ok(ApiResponse<object>.Ok(null, "Plan deactivated.")); }
        catch (KeyNotFoundException ex) { return NotFound(ApiResponse<object>.Fail(ex.Message)); }
    }
}

// ─── NOTIFICATIONS ─────────────────────────────────────────────────────
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;
    public NotificationsController(INotificationService notificationService) { _notificationService = notificationService; }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var notifications = await _notificationService.GetUserNotificationsAsync(GetUserId());
        return Ok(ApiResponse<object>.Ok(notifications));
    }

    [HttpGet("unread-count")]
    public async Task<IActionResult> GetUnreadCount()
    {
        var count = await _notificationService.GetUnreadCountAsync(GetUserId());
        return Ok(ApiResponse<int>.Ok(count));
    }

    [HttpPatch("{id}/read")]
    public async Task<IActionResult> MarkAsRead(Guid id)
    {
        await _notificationService.MarkAsReadAsync(GetUserId(), id);
        return Ok(ApiResponse<object>.Ok(null, "Notification marked as read."));
    }

    [HttpPatch("mark-all-read")]
    public async Task<IActionResult> MarkAllAsRead()
    {
        await _notificationService.MarkAllAsReadAsync(GetUserId());
        return Ok(ApiResponse<object>.Ok(null, "All notifications marked as read."));
    }

    [HttpPost("send-all")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> SendToAll([FromBody] SendNotificationDto dto)
    {
        await _notificationService.SendNotificationToAllAsync(dto.Title, dto.Message, dto.Type);
        return Ok(ApiResponse<object>.Ok(null, "Notification sent to all users."));
    }

    private Guid GetUserId() => Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")!.Value);
}

public class SendNotificationDto
{
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Type { get; set; } = "General";
}

// ─── DASHBOARD ─────────────────────────────────────────────────────────
[ApiController]
[Route("api/admin/[controller]")]
[Authorize(Roles = "Admin,SuperAdmin")]
[Produces("application/json")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;
    public DashboardController(IDashboardService dashboardService) { _dashboardService = dashboardService; }

    [HttpGet]
    public async Task<IActionResult> GetDashboard()
    {
        var dashboard = await _dashboardService.GetAdminDashboardAsync();
        return Ok(ApiResponse<object>.Ok(dashboard));
    }
}
