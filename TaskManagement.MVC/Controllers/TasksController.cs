using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using TaskManagement.Application.DTOs.Project;
using TaskManagement.Application.DTOs.Task;
using TaskManagement.Application.Interfaces;
using TaskManagement.Core.Enums;
using TaskManagement.MVC.ViewModels.Task;

namespace TaskManagement.MVC.Controllers;

[Authorize]
public class TasksController : Controller
{
    private readonly ITaskService _taskService;
    private readonly IProjectService _projectService;
    private readonly IUserService _userService;
    private readonly ILogger<TasksController> _logger;

    public TasksController(
        ITaskService taskService,
        IProjectService projectService,
        IUserService userService,
        ILogger<TasksController> logger)
    {
        _taskService = taskService;
        _projectService = projectService;
        _userService = userService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(TaskFilterParams filterParams)
    {
        try
        {
            var result = await _taskService.GetAllAsync(filterParams, CancellationToken.None);

            var viewModel = new TaskIndexViewModel
            {
                Tasks = result.Items,
                PageNumber = result.PageNumber,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount,
                TotalPages = result.TotalPages,
                FilterParams = filterParams
            };

            await LoadFilterDropdowns();

            return View(viewModel);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching tasks");
            TempData["ErrorMessage"] = "Failed to load tasks";
            return View(new TaskIndexViewModel());
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        try
        {
            var task = await _taskService.GetDetailsAsync(id, CancellationToken.None);
            return View(task);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching task {TaskId}", id);
            TempData["ErrorMessage"] = "Task not found";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Manager,Developer")]
    public async Task<IActionResult> Create(Guid? projectId = null)
    {
        var viewModel = new TaskCreateEditViewModel();

        if (projectId.HasValue)
        {
            viewModel.ProjectId = projectId.Value;
        }

        await LoadCreateEditDropdowns();
        return View(viewModel);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager,Developer")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TaskCreateEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadCreateEditDropdowns();
            return View(model);
        }

        try
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty);

            var createDto = new CreateTaskDto
            {
                Title = model.Title,
                Description = model.Description,
                ProjectId = model.ProjectId,
                Status = model.Status,
                Priority = model.Priority,
                DueDate = model.DueDate,
                Tags = model.Tags
            };

            var result = await _taskService.CreateAsync(createDto, userId, CancellationToken.None);

            _logger.LogInformation("Task {TaskId} created successfully", result.Id);

            TempData["SuccessMessage"] = "Task created successfully!";
            return RedirectToAction(nameof(Details), new { id = result.Id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating task");
            ModelState.AddModelError(string.Empty, ex.Message);
            await LoadCreateEditDropdowns();
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        try
        {
            var task = await _taskService.GetByIdAsync(id, CancellationToken.None);
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty);
            var isAdmin = User.IsInRole("Admin");

            // Check if user is the creator or admin
            if (task.CreatedById != userId && !isAdmin)
            {
                TempData["ErrorMessage"] = "You can only edit tasks created by you.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var viewModel = new TaskCreateEditViewModel
            {
                TaskId = task.Id,
                Title = task.Title,
                Description = task.Description,
                ProjectId = task.ProjectId,
                Status = task.Status,
                Priority = task.Priority,
                DueDate = task.DueDate,
                ActualHours = task.ActualHours,
                ProgressPercentage = task.ProgressPercentage ?? 0
            };

            await LoadCreateEditDropdowns(task.ProjectId, task.Status, task.Priority);
            ViewData["IsEdit"] = true;

            return View("Create", viewModel);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching task {TaskId} for edit", id);
            TempData["ErrorMessage"] = "Task not found";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, TaskCreateEditViewModel model)
    {
        if (id != model.TaskId)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            await LoadCreateEditDropdowns(model.ProjectId, model.Status, model.Priority);
            ViewData["IsEdit"] = true;
            return View("Create", model);
        }

        try
        {
            var updateDto = new UpdateTaskDto
            {
                Title = model.Title,
                Description = model.Description,
                Status = model.Status,
                Priority = model.Priority,
                ActualHours = model.ActualHours,
                ProgressPercentage = model.ProgressPercentage,
                Tags = model.Tags
            };

            await _taskService.UpdateAsync(id, updateDto, CancellationToken.None);

            _logger.LogInformation("Task {TaskId} updated successfully", id);

            TempData["SuccessMessage"] = "Task updated successfully!";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating task {TaskId}", id);
            ModelState.AddModelError(string.Empty, ex.Message);
            await LoadCreateEditDropdowns(model.ProjectId, model.Status, model.Priority);
            ViewData["IsEdit"] = true;
            return View("Create", model);
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _taskService.DeleteAsync(id, CancellationToken.None);

            _logger.LogInformation("Task {TaskId} deleted successfully", id);

            TempData["SuccessMessage"] = "Task deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting task {TaskId}", id);
            TempData["ErrorMessage"] = "Failed to delete task";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> MyTasks()
    {
        try
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty);
            var tasks = await _taskService.GetTasksByUserAsync(userId, CancellationToken.None);

            return View(tasks);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching user tasks");
            TempData["ErrorMessage"] = "Failed to load your tasks";
            return View(new List<Application.DTOs.Task.TaskDto>());
        }
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> AssignTask(Guid id)
    {
        try
        {
            var task = await _taskService.GetByIdAsync(id, CancellationToken.None);
            var users = await _userService.GetActiveUsersAsync(CancellationToken.None);

            var viewModel = new AssignTaskViewModel
            {
                TaskId = id,
                TaskTitle = task.Title
            };

            ViewBag.Users = users.Select(u => new SelectListItem
            {
                Value = u.Id.ToString(),
                Text = $"{u.FullName} ({u.Role})"
            }).ToList();

            return View(viewModel);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading assign task page");
            TempData["ErrorMessage"] = "Failed to load assignment page";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignTask(AssignTaskViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var users = await _userService.GetActiveUsersAsync(CancellationToken.None);
            ViewBag.Users = users.Select(u => new SelectListItem
            {
                Value = u.Id.ToString(),
                Text = $"{u.FullName} ({u.Role})"
            }).ToList();
            return View(model);
        }

        try
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty);

            var assignmentDto = new CreateTaskAssignmentDto
            {
                TaskId = model.TaskId,
                UserId = model.UserId,
                Notes = model.Notes
            };

            await _taskService.AssignTaskAsync(assignmentDto, userId, CancellationToken.None);

            _logger.LogInformation("Task {TaskId} assigned to user {UserId}", model.TaskId, model.UserId);

            TempData["SuccessMessage"] = "Task assigned successfully!";
            return RedirectToAction(nameof(Details), new { id = model.TaskId });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error assigning task");
            ModelState.AddModelError(string.Empty, ex.Message);
            var users = await _userService.GetActiveUsersAsync(CancellationToken.None);
            ViewBag.Users = users.Select(u => new SelectListItem
            {
                Value = u.Id.ToString(),
                Text = $"{u.FullName} ({u.Role})"
            }).ToList();
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(Guid taskId, string comment)
    {
        try
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty);

            var commentDto = new CreateTaskCommentDto
            {
                TaskId = taskId,
                Comment = comment
            };

            await _taskService.AddCommentAsync(commentDto, userId, CancellationToken.None);

            TempData["SuccessMessage"] = "Comment added successfully!";
            return RedirectToAction(nameof(Details), new { id = taskId });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding comment");
            TempData["ErrorMessage"] = "Failed to add comment";
            return RedirectToAction(nameof(Details), new { id = taskId });
        }
    }

    [HttpGet]
    public IActionResult RequestDueDateUpdate(Guid id)
    {
        var viewModel = new RequestDueDateUpdateViewModel
        {
            TaskId = id
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RequestDueDateUpdate(RequestDueDateUpdateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty);

            var requestDto = new CreateDueDateUpdateRequestDto
            {
                TaskId = model.TaskId,
                RequestedDueDate = model.RequestedDueDate,
                Reason = model.Reason
            };

            await _taskService.RequestDueDateUpdateAsync(requestDto, userId, CancellationToken.None);

            _logger.LogInformation("Due date update requested for task {TaskId}", model.TaskId);

            TempData["SuccessMessage"] = "Due date update request submitted successfully!";
            return RedirectToAction(nameof(Details), new { id = model.TaskId });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error requesting due date update");
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> PendingDueDateRequests()
    {
        try
        {
            var requests = await _taskService.GetPendingDueDateRequestsAsync(CancellationToken.None);
            return View(requests);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching pending due date requests");
            TempData["ErrorMessage"] = "Failed to load requests";
            return View(new List<DueDateUpdateRequestDto>());
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReviewDueDateRequest(Guid requestId, bool approved, string? reviewNotes)
    {
        try
        {
            var adminId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty);

            var reviewDto = new ReviewDueDateRequestDto
            {
                Approved = approved,
                ReviewNotes = reviewNotes
            };

            await _taskService.ReviewDueDateRequestAsync(requestId, reviewDto, adminId, CancellationToken.None);

            _logger.LogInformation("Due date request {RequestId} reviewed", requestId);

            TempData["SuccessMessage"] = $"Request {(approved ? "approved" : "rejected")} successfully!";
            return RedirectToAction(nameof(PendingDueDateRequests));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reviewing due date request");
            TempData["ErrorMessage"] = "Failed to review request";
            return RedirectToAction(nameof(PendingDueDateRequests));
        }
    }

    private async Task LoadCreateEditDropdowns(Guid? selectedProjectId = null, Core.Enums.TaskStatus? selectedStatus = null, TaskPriority? selectedPriority = null)
    {
        var projects = await _projectService.GetAllAsync(new ProjectFilterParams { PageSize = 1000 }, CancellationToken.None);

        ViewBag.Projects = projects.Items.Select(p => new SelectListItem
        {
            Value = p.Id.ToString(),
            Text = p.Name,
            Selected = selectedProjectId.HasValue && p.Id == selectedProjectId.Value
        }).ToList();

        ViewBag.StatusList = Enum.GetValues(typeof(Core.Enums.TaskStatus))
            .Cast<Core.Enums.TaskStatus>()
            .Select(s => new SelectListItem
            {
                Value = ((int)s).ToString(),
                Text = s.ToString(),
                Selected = selectedStatus.HasValue && s == selectedStatus.Value
            })
            .ToList();

        ViewBag.PriorityList = Enum.GetValues(typeof(TaskPriority))
            .Cast<TaskPriority>()
            .Select(p => new SelectListItem
            {
                Value = ((int)p).ToString(),
                Text = p.ToString(),
                Selected = selectedPriority.HasValue && p == selectedPriority.Value
            })
            .ToList();

        ViewBag.TagsList = Enum.GetValues(typeof(TaskTag))
            .Cast<TaskTag>()
            .Select(t => new SelectListItem
            {
                Value = ((int)t).ToString(),
                Text = t.ToString()
            })
            .ToList();
    }

    private async Task LoadFilterDropdowns()
    {
        var projects = await _projectService.GetAllAsync(new ProjectFilterParams { PageSize = 1000 }, CancellationToken.None);

        ViewBag.Projects = projects.Items.Select(p => new SelectListItem
        {
            Value = p.Id.ToString(),
            Text = p.Name
        }).ToList();

        ViewBag.StatusList = Enum.GetValues(typeof(Core.Enums.TaskStatus))
            .Cast<Core.Enums.TaskStatus>()
            .Select(s => new SelectListItem
            {
                Value = ((int)s).ToString(),
                Text = s.ToString()
            })
            .ToList();

        ViewBag.PriorityList = Enum.GetValues(typeof(TaskPriority))
            .Cast<TaskPriority>()
            .Select(p => new SelectListItem
            {
                Value = ((int)p).ToString(),
                Text = p.ToString()
            })
            .ToList();
    }
    /// <summary>
    /// Unassign task from user
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UnassignTask(Guid assignmentId, Guid taskId)
    {
        try
        {
            _logger.LogInformation("Unassigning task assignment {AssignmentId}", assignmentId);

            await _taskService.UnassignTaskAsync(assignmentId, CancellationToken.None);

            TempData["SuccessMessage"] = "Task unassigned successfully!";
            return RedirectToAction(nameof(Details), new { id = taskId });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error unassigning task assignment {AssignmentId}", assignmentId);
            TempData["ErrorMessage"] = "Failed to unassign task";
            return RedirectToAction(nameof(Details), new { id = taskId });
        }
    }

    /// <summary>
    /// Complete task assignment
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CompleteAssignment(Guid assignmentId, Guid? taskId = null)
    {
        try
        {
            _logger.LogInformation("Completing task assignment {AssignmentId}", assignmentId);

            await _taskService.CompleteAssignmentAsync(assignmentId, CancellationToken.None);

            TempData["SuccessMessage"] = "Assignment completed successfully!";

            if (taskId.HasValue)
            {
                return RedirectToAction(nameof(Details), new { id = taskId.Value });
            }
            return RedirectToAction(nameof(MyTasks));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error completing task assignment {AssignmentId}", assignmentId);
            TempData["ErrorMessage"] = "Failed to complete assignment";

            if (taskId.HasValue)
            {
                return RedirectToAction(nameof(Details), new { id = taskId.Value });
            }
            return RedirectToAction(nameof(MyTasks));
        }
    }

    /// <summary>
    /// Get due date update requests for a specific task
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetDueDateRequestsByTask(Guid taskId)
    {
        try
        {
            _logger.LogInformation("Fetching due date requests for task {TaskId}", taskId);

            // Get the task details first to show task title
            var task = await _taskService.GetByIdAsync(taskId, CancellationToken.None);
            ViewBag.TaskId = taskId;
            ViewBag.TaskTitle = task.Title;

            var result = await _taskService.GetDueDateRequestsByTaskAsync(taskId, CancellationToken.None);

            return View(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching due date requests for task {TaskId}", taskId);
            TempData["ErrorMessage"] = "Failed to load due date requests";
            return RedirectToAction(nameof(Details), new { id = taskId });
        }
    }
}