using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.Task;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    private readonly ILogger<TasksController> _logger;

    public TasksController(ITaskService taskService, ILogger<TasksController> logger)
    {
        _taskService = taskService;
        _logger = logger;
    }

    /// <summary>
    /// Get all tasks with pagination and filtering
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PaginatedResult<TaskDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PaginatedResult<TaskDto>>>> GetAllTasks(
        [FromQuery] TaskFilterParams filterParams,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching tasks with filters");

        var result = await _taskService.GetAllAsync(filterParams, cancellationToken);

        return Ok(ApiResponse<PaginatedResult<TaskDto>>.SuccessResponse(result));
    }

    /// <summary>
    /// Get task by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<TaskDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<TaskDto>>> GetTaskById(
        Guid id,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching task {TaskId}", id);

        var result = await _taskService.GetByIdAsync(id, cancellationToken);

        return Ok(ApiResponse<TaskDto>.SuccessResponse(result));
    }

    /// <summary>
    /// Get task details with assignments and comments
    /// </summary>
    [HttpGet("{id}/details")]
    [ProducesResponseType(typeof(ApiResponse<TaskDetailsDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<TaskDetailsDto>>> GetTaskDetails(
        Guid id,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching task details for {TaskId}", id);

        var result = await _taskService.GetDetailsAsync(id, cancellationToken);

        return Ok(ApiResponse<TaskDetailsDto>.SuccessResponse(result));
    }

    /// <summary>
    /// Get tasks by project
    /// </summary>
    [HttpGet("by-project/{projectId}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<TaskDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<TaskDto>>>> GetTasksByProject(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching tasks for project {ProjectId}", projectId);

        var result = await _taskService.GetTasksByProjectAsync(projectId, cancellationToken);

        return Ok(ApiResponse<IEnumerable<TaskDto>>.SuccessResponse(result));
    }

    /// <summary>
    /// Get current user's assigned tasks
    /// </summary>
    [HttpGet("my-tasks")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<TaskDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<TaskDto>>>> GetMyTasks(
        CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
                                User.FindFirst("sub")?.Value ??
                                throw new UnauthorizedAccessException());

        _logger.LogInformation("Fetching tasks for user {UserId}", userId);

        var result = await _taskService.GetTasksByUserAsync(userId, cancellationToken);

        return Ok(ApiResponse<IEnumerable<TaskDto>>.SuccessResponse(result));
    }

    /// <summary>
    /// Get overdue tasks
    /// </summary>
    [HttpGet("overdue")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<TaskDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<TaskDto>>>> GetOverdueTasks(
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching overdue tasks");

        var result = await _taskService.GetOverdueTasksAsync(cancellationToken);

        return Ok(ApiResponse<IEnumerable<TaskDto>>.SuccessResponse(result));
    }

    /// <summary>
    /// Get unassigned tasks
    /// </summary>
    [HttpGet("unassigned")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<TaskDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<TaskDto>>>> GetUnassignedTasks(
        [FromQuery] Guid? projectId,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching unassigned tasks");

        var result = await _taskService.GetUnassignedTasksAsync(projectId, cancellationToken);

        return Ok(ApiResponse<IEnumerable<TaskDto>>.SuccessResponse(result));
    }

    /// <summary>
    /// Create new task
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin,Manager,Developer")]
    [ProducesResponseType(typeof(ApiResponse<TaskDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<TaskDto>>> CreateTask(
        [FromBody] CreateTaskDto createDto,
        CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
                                User.FindFirst("sub")?.Value ??
                                throw new UnauthorizedAccessException());

        _logger.LogInformation("Creating new task by user {UserId}", userId);

        var result = await _taskService.CreateAsync(createDto, userId, cancellationToken);

        _logger.LogInformation("Task {TaskId} created successfully", result.Id);

        return CreatedAtAction(
            nameof(GetTaskById),
            new { id = result.Id },
            ApiResponse<TaskDto>.SuccessResponse(result, "Task created successfully"));
    }

    /// <summary>
    /// Update task
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse<TaskDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<TaskDto>>> UpdateTask(
        Guid id,
        [FromBody] UpdateTaskDto updateDto,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Updating task {TaskId}", id);

        var result = await _taskService.UpdateAsync(id, updateDto, cancellationToken);

        _logger.LogInformation("Task {TaskId} updated successfully", id);

        return Ok(ApiResponse<TaskDto>.SuccessResponse(result, "Task updated successfully"));
    }

    /// <summary>
    /// Update task status
    /// </summary>
    [HttpPatch("{id}/status")]
    [ProducesResponseType(typeof(ApiResponse<TaskDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<TaskDto>>> UpdateTaskStatus(
        Guid id,
        [FromBody] UpdateTaskStatusDto statusDto,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Updating status for task {TaskId}", id);

        var result = await _taskService.UpdateStatusAsync(id, statusDto, cancellationToken);

        _logger.LogInformation("Task {TaskId} status updated successfully", id);

        return Ok(ApiResponse<TaskDto>.SuccessResponse(result, "Task status updated successfully"));
    }

    /// <summary>
    /// Delete task
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object>>> DeleteTask(
        Guid id,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Deleting task {TaskId}", id);

        await _taskService.DeleteAsync(id, cancellationToken);

        _logger.LogInformation("Task {TaskId} deleted successfully", id);

        return Ok(ApiResponse<object>.SuccessResponse(null!, "Task deleted successfully"));
    }

    /// <summary>
    /// Assign task to user
    /// </summary>
    [HttpPost("{id}/assign")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponse<TaskAssignmentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<TaskAssignmentDto>>> AssignTask(
        Guid id,
        [FromBody] CreateTaskAssignmentDto assignmentDto,
        CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
                                User.FindFirst("sub")?.Value ??
                                throw new UnauthorizedAccessException());

        assignmentDto.TaskId = id;

        _logger.LogInformation("Assigning task {TaskId} to user {UserId}", id, assignmentDto.UserId);

        var result = await _taskService.AssignTaskAsync(assignmentDto, userId, cancellationToken);

        _logger.LogInformation("Task {TaskId} assigned successfully", id);

        return Ok(ApiResponse<TaskAssignmentDto>.SuccessResponse(result, "Task assigned successfully"));
    }

    /// <summary>
    /// Unassign task
    /// </summary>
    [HttpDelete("assignments/{assignmentId}")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<object>>> UnassignTask(
        Guid assignmentId,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Unassigning task assignment {AssignmentId}", assignmentId);

        await _taskService.UnassignTaskAsync(assignmentId, cancellationToken);

        return Ok(ApiResponse<object>.SuccessResponse(null!, "Task unassigned successfully"));
    }

    /// <summary>
    /// Complete task assignment
    /// </summary>
    [HttpPatch("assignments/{assignmentId}/complete")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<object>>> CompleteAssignment(
        Guid assignmentId,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Completing task assignment {AssignmentId}", assignmentId);

        await _taskService.CompleteAssignmentAsync(assignmentId, cancellationToken);

        return Ok(ApiResponse<object>.SuccessResponse(null!, "Assignment completed successfully"));
    }

    /// <summary>
    /// Add comment to task
    /// </summary>
    [HttpPost("{id}/comments")]
    [ProducesResponseType(typeof(ApiResponse<TaskCommentDto>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<TaskCommentDto>>> AddComment(
        Guid id,
        [FromBody] CreateTaskCommentDto commentDto,
        CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
                                User.FindFirst("sub")?.Value ??
                                throw new UnauthorizedAccessException());

        commentDto.TaskId = id;

        _logger.LogInformation("Adding comment to task {TaskId}", id);

        var result = await _taskService.AddCommentAsync(commentDto, userId, cancellationToken);

        return Ok(ApiResponse<TaskCommentDto>.SuccessResponse(result, "Comment added successfully"));
    }

    /// <summary>
    /// Get task comments
    /// </summary>
    [HttpGet("{id}/comments")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<TaskCommentDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<TaskCommentDto>>>> GetTaskComments(
        Guid id,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching comments for task {TaskId}", id);

        var result = await _taskService.GetTaskCommentsAsync(id, cancellationToken);

        return Ok(ApiResponse<IEnumerable<TaskCommentDto>>.SuccessResponse(result));
    }
    // -----------------------
    // ADDED: DUE DATE UPDATE REQUEST ENDPOINTS
    // -----------------------

    /// <summary>
    /// Request due date update for a task
    /// </summary>
    [HttpPost("{id}/request-due-date-update")]
    [ProducesResponseType(typeof(ApiResponse<DueDateUpdateRequestDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<DueDateUpdateRequestDto>>> RequestDueDateUpdate(
        Guid id,
        [FromBody] CreateDueDateUpdateRequestDto requestDto,
        CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
                                User.FindFirst("sub")?.Value ??
                                throw new UnauthorizedAccessException());

        requestDto.TaskId = id;

        _logger.LogInformation("User {UserId} requesting due date update for task {TaskId}", userId, id);

        var result = await _taskService.RequestDueDateUpdateAsync(requestDto, userId, cancellationToken);

        _logger.LogInformation("Due date update request created with ID {RequestId}", result.Id);

        return CreatedAtAction(
            nameof(GetDueDateRequestsByTask),
            new { taskId = id },
            ApiResponse<DueDateUpdateRequestDto>.SuccessResponse(result, "Due date update request submitted successfully"));
    }

    /// <summary>
    /// Review (approve/reject) due date update request - Admin only
    /// </summary>
    [HttpPatch("due-date-requests/{requestId}/review")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<DueDateUpdateRequestDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<DueDateUpdateRequestDto>>> ReviewDueDateRequest(
        Guid requestId,
        [FromBody] ReviewDueDateRequestDto reviewDto,
        CancellationToken cancellationToken)
    {
        var adminId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
                                 User.FindFirst("sub")?.Value ??
                                 throw new UnauthorizedAccessException());

        _logger.LogInformation("Admin {AdminId} reviewing due date request {RequestId}", adminId, requestId);

        var result = await _taskService.ReviewDueDateRequestAsync(requestId, reviewDto, adminId, cancellationToken);

        var message = reviewDto.Approved ? "Due date update request approved" : "Due date update request rejected";
        _logger.LogInformation("{Message} for request {RequestId}", message, requestId);

        return Ok(ApiResponse<DueDateUpdateRequestDto>.SuccessResponse(result, message));
    }

    /// <summary>
    /// Get all pending due date update requests - Admin only
    /// </summary>
    [HttpGet("due-date-requests/pending")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<DueDateUpdateRequestDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<DueDateUpdateRequestDto>>>> GetPendingDueDateRequests(
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching pending due date update requests");

        var result = await _taskService.GetPendingDueDateRequestsAsync(cancellationToken);

        return Ok(ApiResponse<IEnumerable<DueDateUpdateRequestDto>>.SuccessResponse(result));
    }

    /// <summary>
    /// Get due date update requests for a specific task
    /// </summary>
    [HttpGet("{taskId}/due-date-requests")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<DueDateUpdateRequestDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<DueDateUpdateRequestDto>>>> GetDueDateRequestsByTask(
        Guid taskId,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching due date requests for task {TaskId}", taskId);

        var result = await _taskService.GetDueDateRequestsByTaskAsync(taskId, cancellationToken);

        return Ok(ApiResponse<IEnumerable<DueDateUpdateRequestDto>>.SuccessResponse(result));
    }
}
