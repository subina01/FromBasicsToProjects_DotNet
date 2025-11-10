using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.Report;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;
    private readonly ILogger<ReportsController> _logger;

    public ReportsController(IReportService reportService, ILogger<ReportsController> logger)
    {
        _reportService = reportService;
        _logger = logger;
    }

    /// <summary>
    /// Get dashboard statistics
    /// </summary>
    [HttpGet("dashboard")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponse<DashboardDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<DashboardDto>>> GetDashboard(
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching dashboard data");

        var result = await _reportService.GetDashboardAsync(cancellationToken);

        return Ok(ApiResponse<DashboardDto>.SuccessResponse(result));
    }

    /// <summary>
    /// Get project progress report
    /// </summary>
    [HttpGet("projects/{projectId}/progress")]
    [ProducesResponseType(typeof(ApiResponse<ProjectProgressDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProjectProgressDto>>> GetProjectProgress(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching progress report for project {ProjectId}", projectId);

        var result = await _reportService.GetProjectProgressAsync(projectId, cancellationToken);

        return Ok(ApiResponse<ProjectProgressDto>.SuccessResponse(result));
    }

    /// <summary>
    /// Get all projects progress
    /// </summary>
    [HttpGet("projects/progress")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ProjectProgressDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<ProjectProgressDto>>>> GetAllProjectsProgress(
        [FromQuery] ReportFilterParams filterParams,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching progress for all projects");

        var result = await _reportService.GetAllProjectsProgressAsync(filterParams, cancellationToken);

        return Ok(ApiResponse<IEnumerable<ProjectProgressDto>>.SuccessResponse(result));
    }

    /// <summary>
    /// Get user productivity report
    /// </summary>
    [HttpGet("users/{userId}/productivity")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponse<UserProductivityDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<UserProductivityDto>>> GetUserProductivity(
        Guid userId,
        [FromQuery] ReportFilterParams filterParams,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching productivity report for user {UserId}", userId);

        var result = await _reportService.GetUserProductivityAsync(userId, filterParams, cancellationToken);

        return Ok(ApiResponse<UserProductivityDto>.SuccessResponse(result));
    }

    /// <summary>
    /// Get team productivity report
    /// </summary>
    [HttpGet("team/productivity")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<UserProductivityDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<UserProductivityDto>>>> GetTeamProductivity(
        [FromQuery] ReportFilterParams filterParams,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching team productivity report");

        var result = await _reportService.GetTeamProductivityAsync(filterParams, cancellationToken);

        return Ok(ApiResponse<IEnumerable<UserProductivityDto>>.SuccessResponse(result));
    }

    /// <summary>
    /// Get task statistics
    /// </summary>
    [HttpGet("tasks/statistics")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponse<TaskStatisticsDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<TaskStatisticsDto>>> GetTaskStatistics(
        [FromQuery] ReportFilterParams filterParams,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching task statistics");

        var result = await _reportService.GetTaskStatisticsAsync(filterParams, cancellationToken);

        return Ok(ApiResponse<TaskStatisticsDto>.SuccessResponse(result));
    }
}