using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.Project;
using TaskManagement.Application.Interfaces;
using TaskManagement.Core.Enums;

namespace TaskManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;
    private readonly ILogger<ProjectsController> _logger;

    public ProjectsController(IProjectService projectService, ILogger<ProjectsController> logger)
    {
        _projectService = projectService;
        _logger = logger;
    }

    /// <summary>
    /// Get all projects with pagination and filtering
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PaginatedResult<ProjectDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PaginatedResult<ProjectDto>>>> GetAllProjects(
        [FromQuery] ProjectFilterParams filterParams,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching projects with filters");

        var result = await _projectService.GetAllAsync(filterParams, cancellationToken);

        return Ok(ApiResponse<PaginatedResult<ProjectDto>>.SuccessResponse(result));
    }

    /// <summary>
    /// Get project by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<ProjectDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProjectDto>>> GetProjectById(
        Guid id,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching project {ProjectId}", id);

        var result = await _projectService.GetByIdAsync(id, cancellationToken);

        return Ok(ApiResponse<ProjectDto>.SuccessResponse(result));
    }

    /// <summary>
    /// Get project details with tasks
    /// </summary>
    [HttpGet("{id}/details")]
    [ProducesResponseType(typeof(ApiResponse<ProjectDetailsDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProjectDetailsDto>>> GetProjectDetails(
        Guid id,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching project details for {ProjectId}", id);

        var result = await _projectService.GetDetailsAsync(id, cancellationToken);

        return Ok(ApiResponse<ProjectDetailsDto>.SuccessResponse(result));
    }

    /// <summary>
    /// Get projects by status
    /// </summary>
    [HttpGet("by-status/{status}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ProjectDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<ProjectDto>>>> GetProjectsByStatus(
        ProjectStatus status,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching projects with status {Status}", status);

        var result = await _projectService.GetProjectsByStatusAsync(status, cancellationToken);

        return Ok(ApiResponse<IEnumerable<ProjectDto>>.SuccessResponse(result));
    }

    /// <summary>
    /// Get current user's projects
    /// </summary>
    [HttpGet("my-projects")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ProjectDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<ProjectDto>>>> GetMyProjects(
        CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
                                User.FindFirst("sub")?.Value ??
                                throw new UnauthorizedAccessException());

        _logger.LogInformation("Fetching projects for user {UserId}", userId);

        var result = await _projectService.GetUserProjectsAsync(userId, cancellationToken);

        return Ok(ApiResponse<IEnumerable<ProjectDto>>.SuccessResponse(result));
    }

    /// <summary>
    /// Get overdue projects
    /// </summary>
    [HttpGet("overdue")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ProjectDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<ProjectDto>>>> GetOverdueProjects(
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching overdue projects");

        var result = await _projectService.GetOverdueProjectsAsync(cancellationToken);

        return Ok(ApiResponse<IEnumerable<ProjectDto>>.SuccessResponse(result));
    }

    /// <summary>
    /// Create new project
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponse<ProjectDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<ProjectDto>>> CreateProject(
        [FromBody] CreateProjectDto createDto,
        CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
                                User.FindFirst("sub")?.Value ??
                                throw new UnauthorizedAccessException());

        _logger.LogInformation("Creating new project by user {UserId}", userId);

        var result = await _projectService.CreateAsync(createDto, userId, cancellationToken);

        _logger.LogInformation("Project {ProjectId} created successfully", result.Id);

        return CreatedAtAction(
            nameof(GetProjectById),
            new { id = result.Id },
            ApiResponse<ProjectDto>.SuccessResponse(result, "Project created successfully"));
    }

    /// <summary>
    /// Update project
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponse<ProjectDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProjectDto>>> UpdateProject(
        Guid id,
        [FromBody] UpdateProjectDto updateDto,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Updating project {ProjectId}", id);

        var result = await _projectService.UpdateAsync(id, updateDto, cancellationToken);

        _logger.LogInformation("Project {ProjectId} updated successfully", id);

        return Ok(ApiResponse<ProjectDto>.SuccessResponse(result, "Project updated successfully"));
    }

    /// <summary>
    /// Delete project
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object>>> DeleteProject(
        Guid id,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Deleting project {ProjectId}", id);

        await _projectService.DeleteAsync(id, cancellationToken);

        _logger.LogInformation("Project {ProjectId} deleted successfully", id);

        return Ok(ApiResponse<object>.SuccessResponse(null!, "Project deleted successfully"));
    }

    // ADDED: Admin-only endpoint to update project end date
    /// <summary>
    /// Update project end date - Admin only
    /// </summary>
    [HttpPatch("{id}/end-date")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<ProjectDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProjectDto>>> UpdateProjectEndDate(
        Guid id,
        [FromBody] UpdateProjectEndDateDto updateDto,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Admin updating end date for project {ProjectId}", id);

        var result = await _projectService.UpdateProjectEndDateAsync(id, updateDto, cancellationToken);

        _logger.LogInformation("Project {ProjectId} end date updated successfully", id);

        return Ok(ApiResponse<ProjectDto>.SuccessResponse(result, "Project end date updated successfully"));
    }
}