using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.DTOs.Report;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.MVC.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly IReportService _reportService;
    private readonly ILogger<HomeController> _logger;

    public HomeController(IReportService reportService, ILogger<HomeController> logger)
    {
        _reportService = reportService;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            if (User.IsInRole("Admin") || User.IsInRole("Manager"))
            {
                var dashboard = await _reportService.GetDashboardAsync(CancellationToken.None);
                return View(dashboard);
            }
            else
            {
                // For regular users, redirect to their tasks
                return RedirectToAction("MyTasks", "Tasks");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading dashboard");
            return View(new DashboardDto());
        }
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }
}

[Authorize]
public class ReportsController : Controller
{
    private readonly IReportService _reportService;
    private readonly ILogger<ReportsController> _logger;

    public ReportsController(IReportService reportService, ILogger<ReportsController> logger)
    {
        _reportService = reportService;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Dashboard()
    {
        try
        {
            var dashboard = await _reportService.GetDashboardAsync(CancellationToken.None);
            return View(dashboard);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading dashboard");
            TempData["ErrorMessage"] = "Failed to load dashboard";
            return View(new DashboardDto());
        }
    }

    [HttpGet]
    public async Task<IActionResult> ProjectProgress(Guid projectId)
    {
        try
        {
            var progress = await _reportService.GetProjectProgressAsync(projectId, CancellationToken.None);
            return View(progress);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading project progress");
            TempData["ErrorMessage"] = "Failed to load project progress";
            return RedirectToAction("Index", "Projects");
        }
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> AllProjectsProgress(ReportFilterParams filterParams)
    {
        try
        {
            var progress = await _reportService.GetAllProjectsProgressAsync(filterParams, CancellationToken.None);
            return View(progress);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading all projects progress");
            TempData["ErrorMessage"] = "Failed to load projects progress";
            return View(new List<ProjectProgressDto>());
        }
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> UserProductivity(Guid userId, ReportFilterParams filterParams)
    {
        try
        {
            var productivity = await _reportService.GetUserProductivityAsync(userId, filterParams, CancellationToken.None);
            return View(productivity);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading user productivity");
            TempData["ErrorMessage"] = "Failed to load user productivity";
            return RedirectToAction("Index", "Users");
        }
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> TeamProductivity(ReportFilterParams filterParams)
    {
        try
        {
            var productivity = await _reportService.GetTeamProductivityAsync(filterParams, CancellationToken.None);
            return View(productivity);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading team productivity");
            TempData["ErrorMessage"] = "Failed to load team productivity";
            return View(new List<UserProductivityDto>());
        }
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> TaskStatistics(ReportFilterParams filterParams)
    {
        try
        {
            var statistics = await _reportService.GetTaskStatisticsAsync(filterParams, CancellationToken.None);
            return View(statistics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading task statistics");
            TempData["ErrorMessage"] = "Failed to load task statistics";
            return View(new TaskStatisticsDto());
        }
    }
}
