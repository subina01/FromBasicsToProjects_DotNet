using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.User;
using TaskManagement.Application.Interfaces;
using TaskManagement.Core.Enums;

namespace TaskManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    /// <summary>
    /// Get all users with pagination and filtering
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponse<PaginatedResult<UserDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PaginatedResult<UserDto>>>> GetAllUsers(
        [FromQuery] UserFilterParams filterParams,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching users with filters");

        var result = await _userService.GetAllAsync(filterParams, cancellationToken);

        return Ok(ApiResponse<PaginatedResult<UserDto>>.SuccessResponse(result));
    }

    /// <summary>
    /// Get user by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetUserById(
        Guid id,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching user {UserId}", id);

        var result = await _userService.GetByIdAsync(id, cancellationToken);

        return Ok(ApiResponse<UserDto>.SuccessResponse(result));
    }

    /// <summary>
    /// Get current user profile
    /// </summary>
    [HttpGet("profile")]
    [ProducesResponseType(typeof(ApiResponse<UserProfileDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> GetProfile(
        CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
                                User.FindFirst("sub")?.Value ??
                                throw new UnauthorizedAccessException());

        _logger.LogInformation("Fetching profile for user {UserId}", userId);

        var result = await _userService.GetProfileAsync(userId, cancellationToken);

        return Ok(ApiResponse<UserProfileDto>.SuccessResponse(result));
    }

    /// <summary>
    /// Get users by role
    /// </summary>
    [HttpGet("by-role/{role}")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<UserDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<UserDto>>>> GetUsersByRole(
        UserRole role,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching users with role {Role}", role);

        var result = await _userService.GetUsersByRoleAsync(role, cancellationToken);

        return Ok(ApiResponse<IEnumerable<UserDto>>.SuccessResponse(result));
    }

    /// <summary>
    /// Get active users
    /// </summary>
    [HttpGet("active")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<UserDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<UserDto>>>> GetActiveUsers(
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching active users");

        var result = await _userService.GetActiveUsersAsync(cancellationToken);

        return Ok(ApiResponse<IEnumerable<UserDto>>.SuccessResponse(result));
    }

    /// <summary>
    /// Create new user
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<UserDto>>> CreateUser(
        [FromBody] CreateUserDto createDto,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Creating new user with email {Email}", createDto.Email);

        var result = await _userService.CreateAsync(createDto, cancellationToken);

        _logger.LogInformation("User {UserId} created successfully", result.Id);

        return CreatedAtAction(
            nameof(GetUserById),
            new { id = result.Id },
            ApiResponse<UserDto>.SuccessResponse(result, "User created successfully"));
    }

    /// <summary>
    /// Update user
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<UserDto>>> UpdateUser(
        Guid id,
        [FromBody] UpdateUserDto updateDto,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Updating user {UserId}", id);

        var result = await _userService.UpdateAsync(id, updateDto, cancellationToken);

        _logger.LogInformation("User {UserId} updated successfully", id);

        return Ok(ApiResponse<UserDto>.SuccessResponse(result, "User updated successfully"));
    }

    /// <summary>
    /// Delete user
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object>>> DeleteUser(
        Guid id,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Deleting user {UserId}", id);

        await _userService.DeleteAsync(id, cancellationToken);

        _logger.LogInformation("User {UserId} deleted successfully", id);

        return Ok(ApiResponse<object>.SuccessResponse(null!, "User deleted successfully"));
    }
}