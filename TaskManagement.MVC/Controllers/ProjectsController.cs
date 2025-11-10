using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using TaskManagement.Application.DTOs.Project;
using TaskManagement.Application.Interfaces;
using TaskManagement.Core.Enums;
using TaskManagement.MVC.ViewModels.Project;

namespace TaskManagement.MVC.Controllers;
[Authorize]
public class ProjectsController : Controller
{
    private readonly IProjectService _projectService;
    private readonly ILogger<ProjectsController> _logger;

    public ProjectsController(IProjectService projectService, ILogger<ProjectsController> logger)
    {
        _projectService = projectService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(ProjectFilterParams filterParams)
    {
        try
        {
            var result = await _projectService.GetAllAsync(filterParams, CancellationToken.None);

            var viewModel = new ProjectIndexViewModel
            {
                Projects = result.Items,
                PageNumber = result.PageNumber,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount,
                TotalPages = result.TotalPages,
                FilterParams = filterParams
            };

            ViewBag.StatusList = Enum.GetValues(typeof(ProjectStatus))
                .Cast<ProjectStatus>()
                .Select(s => new SelectListItem { Value = ((int)s).ToString(), Text = s.ToString() })
                .ToList();

            return View(viewModel);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching projects");
            TempData["ErrorMessage"] = "Failed to load projects";
            return View(new ProjectIndexViewModel());
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        try
        {
            var project = await _projectService.GetDetailsAsync(id, CancellationToken.None);
            return View(project);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching project {ProjectId}", id);
            TempData["ErrorMessage"] = "Project not found";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Manager")]
    public IActionResult Create()
    {
        ViewBag.StatusList = GetProjectStatusList();
        return View(new ProjectCreateEditViewModel());
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProjectCreateEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.StatusList = GetProjectStatusList();
            return View(model);
        }

        try
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty);

            var createDto = new CreateProjectDto
            {
                Name = model.Name,
                Description = model.Description,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                Status = model.Status,
                Budget = model.Budget,
                ClientName = model.ClientName
            };

            var result = await _projectService.CreateAsync(createDto, userId, CancellationToken.None);

            _logger.LogInformation("Project {ProjectId} created successfully", result.Id);

            TempData["SuccessMessage"] = "Project created successfully!";
            return RedirectToAction(nameof(Details), new { id = result.Id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating project. Make sure this project name is not still available in database. Previous Record Might Exits");
            ModelState.AddModelError(string.Empty, ex.Message);
            ViewBag.StatusList = GetProjectStatusList();
            return View(model);
        }
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Edit(Guid id)
    {
        try
        {
            var project = await _projectService.GetByIdAsync(id, CancellationToken.None);

            var viewModel = new ProjectCreateEditViewModel
            {
                ProjectId = project.Id,
                Name = project.Name,
                Description = project.Description,
                StartDate = project.StartDate,
                EndDate = project.EndDate,
                Status = project.Status,
                Budget = project.Budget,
                ClientName = project.ClientName
            };

            ViewBag.StatusList = GetProjectStatusList(project.Status);
            ViewData["IsEdit"] = true;

            return View("Create", viewModel);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching project {ProjectId} for edit", id);
            TempData["ErrorMessage"] = "Project not found";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, ProjectCreateEditViewModel model)
    {
        if (id != model.ProjectId)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            ViewBag.StatusList = GetProjectStatusList(model.Status);
            ViewData["IsEdit"] = true;
            return View("Create", model);
        }

        try
        {
            var updateDto = new UpdateProjectDto
            {
                Name = model.Name,
                Description = model.Description,
                StartDate = model.StartDate,
                Status = model.Status,
                Budget = model.Budget,
                ClientName = model.ClientName
            };

            await _projectService.UpdateAsync(id, updateDto, CancellationToken.None);

            _logger.LogInformation("Project {ProjectId} updated successfully", id);

            TempData["SuccessMessage"] = "Project updated successfully!";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating project {ProjectId}", id);
            ModelState.AddModelError(string.Empty, ex.Message);
            ViewBag.StatusList = GetProjectStatusList(model.Status);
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
            await _projectService.DeleteAsync(id, CancellationToken.None);

            _logger.LogInformation("Project {ProjectId} deleted successfully", id);

            TempData["SuccessMessage"] = "Project deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting project {ProjectId}.", id);
            TempData["ErrorMessage"] = "Failed to delete project. Before deleting project make sure you delete its tasks First.";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> MyProjects()
    {
        try
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty);
            var projects = await _projectService.GetUserProjectsAsync(userId, CancellationToken.None);

            return View(projects);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching user projects");
            TempData["ErrorMessage"] = "Failed to load your projects";
            return View(new List<Application.DTOs.Project.ProjectDto>());
        }
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult UpdateEndDate(Guid id)
    {
        var viewModel = new UpdateProjectEndDateViewModel
        {
            ProjectId = id
        };

        return View(viewModel);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateEndDate(UpdateProjectEndDateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var updateDto = new UpdateProjectEndDateDto
            {
                EndDate = model.EndDate,
                Reason = model.Reason
            };

            await _projectService.UpdateProjectEndDateAsync(model.ProjectId, updateDto, CancellationToken.None);

            _logger.LogInformation("Project {ProjectId} end date updated", model.ProjectId);

            TempData["SuccessMessage"] = "Project end date updated successfully!";
            return RedirectToAction(nameof(Details), new { id = model.ProjectId });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating project end date.It must be in Future.");
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    private List<SelectListItem> GetProjectStatusList(ProjectStatus? selectedStatus = null)
    {
        return Enum.GetValues(typeof(ProjectStatus))
            .Cast<ProjectStatus>()
            .Select(s => new SelectListItem
            {
                Value = ((int)s).ToString(),
                Text = s.ToString(),
                Selected = selectedStatus.HasValue && s == selectedStatus.Value
            })
            .ToList();
    }
}