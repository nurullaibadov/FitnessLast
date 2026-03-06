using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using BenFitness.Application.DTOs.Common;
using BenFitness.Application.DTOs.Workout;
using BenFitness.Application.Interfaces.Services;

namespace BenFitness.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class WorkoutsController : ControllerBase
{
    private readonly IWorkoutService _workoutService;

    public WorkoutsController(IWorkoutService workoutService) { _workoutService = workoutService; }

    /// <summary>Get all published workouts (paginated)</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] PaginationParams pagination,
        [FromQuery] bool? isPremium = null,
        [FromQuery] Guid? categoryId = null,
        [FromQuery] string? type = null)
    {
        var workouts = await _workoutService.GetAllAsync(pagination, isPremium, categoryId, type);
        return Ok(ApiResponse<PagedResult<WorkoutDto>>.Ok(workouts));
    }

    /// <summary>Get workout by ID</summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        try
        {
            var userId = TryGetUserId();
            var workout = await _workoutService.GetByIdAsync(id, userId);
            return Ok(ApiResponse<WorkoutDto>.Ok(workout));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<object>.Fail(ex.Message));
        }
    }

    /// <summary>Get user's favorite workouts</summary>
    [HttpGet("favorites")]
    [Authorize]
    public async Task<IActionResult> GetFavorites([FromQuery] PaginationParams pagination)
    {
        var favorites = await _workoutService.GetFavoritesAsync(GetUserId(), pagination);
        return Ok(ApiResponse<PagedResult<WorkoutDto>>.Ok(favorites));
    }

    /// <summary>Toggle favorite workout</summary>
    [HttpPost("{id}/favorite")]
    [Authorize]
    public async Task<IActionResult> ToggleFavorite(Guid id)
    {
        await _workoutService.ToggleFavoriteAsync(GetUserId(), id);
        return Ok(ApiResponse<object>.Ok(null, "Favorite toggled successfully."));
    }

    /// <summary>Log a completed workout</summary>
    [HttpPost("log")]
    [Authorize]
    public async Task<IActionResult> LogWorkout([FromBody] WorkoutLogRequestDto dto)
    {
        var log = await _workoutService.LogWorkoutAsync(GetUserId(), dto);
        return Ok(ApiResponse<WorkoutLogResponseDto>.Ok(log, "Workout logged successfully."));
    }

    /// <summary>Get user's workout history</summary>
    [HttpGet("history")]
    [Authorize]
    public async Task<IActionResult> GetHistory([FromQuery] PaginationParams pagination)
    {
        var history = await _workoutService.GetUserLogsAsync(GetUserId(), pagination);
        return Ok(ApiResponse<PagedResult<WorkoutLogResponseDto>>.Ok(history));
    }

    // ─── ADMIN ENDPOINTS ────────────────────────────────────────────

    /// <summary>Create a new workout (Admin)</summary>
    [HttpPost]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Create([FromBody] CreateWorkoutDto dto)
    {
        var workout = await _workoutService.CreateAsync(dto, GetUserId());
        return Ok(ApiResponse<WorkoutDto>.Ok(workout, "Workout created successfully."));
    }

    /// <summary>Update workout (Admin)</summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateWorkoutDto dto)
    {
        try
        {
            var workout = await _workoutService.UpdateAsync(id, dto);
            return Ok(ApiResponse<WorkoutDto>.Ok(workout, "Workout updated."));
        }
        catch (KeyNotFoundException ex) { return NotFound(ApiResponse<object>.Fail(ex.Message)); }
    }

    /// <summary>Publish workout (Admin)</summary>
    [HttpPatch("{id}/publish")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Publish(Guid id)
    {
        await _workoutService.PublishAsync(id);
        return Ok(ApiResponse<object>.Ok(null, "Workout published."));
    }

    /// <summary>Unpublish workout (Admin)</summary>
    [HttpPatch("{id}/unpublish")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Unpublish(Guid id)
    {
        await _workoutService.UnpublishAsync(id);
        return Ok(ApiResponse<object>.Ok(null, "Workout unpublished."));
    }

    /// <summary>Delete workout (Admin)</summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _workoutService.DeleteAsync(id);
            return Ok(ApiResponse<object>.Ok(null, "Workout deleted."));
        }
        catch (KeyNotFoundException ex) { return NotFound(ApiResponse<object>.Fail(ex.Message)); }
    }

    private Guid GetUserId() => Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value
        ?? User.FindFirst("sub")?.Value ?? throw new UnauthorizedAccessException());

    private Guid? TryGetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value;
        return claim != null ? Guid.Parse(claim) : null;
    }
}
