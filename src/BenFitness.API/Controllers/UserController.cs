using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using BenFitness.Application.DTOs.Common;
using BenFitness.Application.DTOs.User;
using BenFitness.Application.Interfaces.Services;

namespace BenFitness.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class ProfileController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ISubscriptionService _subscriptionService;
    private readonly IProgressService _progressService;

    public ProfileController(IUserService userService, ISubscriptionService subscriptionService, IProgressService progressService)
    {
        _userService = userService;
        _subscriptionService = subscriptionService;
        _progressService = progressService;
    }

    /// <summary>Get current user profile</summary>
    [HttpGet]
    public async Task<IActionResult> GetProfile()
    {
        var userId = GetUserId();
        var profile = await _userService.GetProfileAsync(userId);
        return Ok(ApiResponse<UserProfileDto>.Ok(profile));
    }

    /// <summary>Update current user profile</summary>
    [HttpPut]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequestDto dto)
    {
        var userId = GetUserId();
        var profile = await _userService.UpdateProfileAsync(userId, dto);
        return Ok(ApiResponse<UserProfileDto>.Ok(profile, "Profile updated successfully."));
    }

    /// <summary>Upload profile image</summary>
    [HttpPost("image")]
    public async Task<IActionResult> UploadProfileImage(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest(ApiResponse<object>.Fail("No file uploaded."));

        if (file.Length > 5 * 1024 * 1024) // 5MB
            return BadRequest(ApiResponse<object>.Fail("File size must be less than 5MB."));

        using var stream = file.OpenReadStream();
        var imageUrl = await _userService.UploadProfileImageAsync(GetUserId(), stream, file.FileName);
        return Ok(ApiResponse<string>.Ok(imageUrl, "Profile image uploaded successfully."));
    }

    /// <summary>Get user workout statistics</summary>
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var stats = await _userService.GetUserStatsAsync(GetUserId());
        return Ok(ApiResponse<UserStatsDto>.Ok(stats));
    }

    /// <summary>Get user active subscription</summary>
    [HttpGet("subscription")]
    public async Task<IActionResult> GetActiveSubscription()
    {
        var sub = await _subscriptionService.GetUserActiveSubscriptionAsync(GetUserId());
        return Ok(ApiResponse<object>.Ok(sub));
    }

    /// <summary>Get user subscription history</summary>
    [HttpGet("subscription/history")]
    public async Task<IActionResult> GetSubscriptionHistory()
    {
        var history = await _subscriptionService.GetUserSubscriptionHistoryAsync(GetUserId());
        return Ok(ApiResponse<object>.Ok(history));
    }

    /// <summary>Get user progress records</summary>
    [HttpGet("progress")]
    public async Task<IActionResult> GetProgress()
    {
        var progress = await _progressService.GetUserProgressAsync(GetUserId());
        return Ok(ApiResponse<object>.Ok(progress));
    }

    /// <summary>Add progress record</summary>
    [HttpPost("progress")]
    public async Task<IActionResult> AddProgress([FromBody] CreateUserProgressDto dto)
    {
        var progress = await _progressService.AddProgressAsync(GetUserId(), dto);
        return Ok(ApiResponse<UserProgressDto>.Ok(progress, "Progress recorded successfully."));
    }

    /// <summary>Delete progress record</summary>
    [HttpDelete("progress/{progressId}")]
    public async Task<IActionResult> DeleteProgress(Guid progressId)
    {
        try
        {
            await _progressService.DeleteProgressAsync(GetUserId(), progressId);
            return Ok(ApiResponse<object>.Ok(null, "Progress record deleted."));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<object>.Fail(ex.Message));
        }
    }

    private Guid GetUserId() => Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value
        ?? User.FindFirst("sub")?.Value ?? throw new UnauthorizedAccessException());
}

// Admin User Management
[ApiController]
[Route("api/admin/users")]
[Authorize(Roles = "Admin,SuperAdmin")]
[Produces("application/json")]
public class AdminUsersController : ControllerBase
{
    private readonly IUserService _userService;

    public AdminUsersController(IUserService userService) { _userService = userService; }

    /// <summary>Get all users (paginated)</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParams pagination)
    {
        var users = await _userService.GetAllUsersAsync(pagination);
        return Ok(ApiResponse<PagedResult<UserListDto>>.Ok(users));
    }

    /// <summary>Get user by ID</summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        try
        {
            var user = await _userService.GetUserByIdAsync(id);
            return Ok(ApiResponse<UserProfileDto>.Ok(user));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<object>.Fail(ex.Message));
        }
    }

    /// <summary>Create user (admin)</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AdminCreateUserDto dto)
    {
        try
        {
            var user = await _userService.AdminCreateUserAsync(dto);
            return Ok(ApiResponse<UserProfileDto>.Ok(user, "User created successfully."));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<object>.Fail(ex.Message));
        }
    }

    /// <summary>Update user (admin)</summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] AdminUpdateUserDto dto)
    {
        try
        {
            var user = await _userService.AdminUpdateUserAsync(id, dto);
            return Ok(ApiResponse<UserProfileDto>.Ok(user, "User updated successfully."));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<object>.Fail(ex.Message));
        }
    }

    /// <summary>Soft delete user</summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _userService.DeleteUserAsync(id);
            return Ok(ApiResponse<object>.Ok(null, "User deleted."));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<object>.Fail(ex.Message));
        }
    }

    /// <summary>Toggle user active/inactive</summary>
    [HttpPatch("{id}/toggle-active")]
    public async Task<IActionResult> ToggleActive(Guid id)
    {
        try
        {
            await _userService.ToggleUserActiveAsync(id);
            return Ok(ApiResponse<object>.Ok(null, "User status updated."));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<object>.Fail(ex.Message));
        }
    }
}
