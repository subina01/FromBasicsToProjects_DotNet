using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Application.DTOs.Report;
using TaskManagement.Application.Exceptions;
using TaskManagement.Application.Interfaces;
using TaskManagement.Core.Enums;
using TaskManagement.Core.Interfaces;


namespace TaskManagement.Application.Services;

public class ReportService : IReportService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ReportService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<DashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var allProjects = await _unitOfWork.Projects.GetAllAsync(cancellationToken);
        var allTasks = await _unitOfWork.Tasks.GetAllAsync(cancellationToken);
        var allUsers = await _unitOfWork.Users.GetAllAsync(cancellationToken);

        var projectsList = allProjects.ToList();
        var tasksList = allTasks.ToList();
        var usersList = allUsers.ToList();

        var dashboard = new DashboardDto
        {
            TotalProjects = projectsList.Count,
            ActiveProjects = projectsList.Count(p => p.Status == ProjectStatus.Active),
            CompletedProjects = projectsList.Count(p => p.Status == ProjectStatus.Completed),
            TotalTasks = tasksList.Count,
            CompletedTasks = tasksList.Count(t => t.Status == Core.Enums.TaskStatus.Completed),
            InProgressTasks = tasksList.Count(t => t.Status == Core.Enums.TaskStatus.InProgress),
            OverdueTasks = tasksList.Count(t => t.IsOverdue),
            TotalUsers = usersList.Count,
            ActiveUsers = usersList.Count(u => u.IsActive),
            OverallCompletionRate = tasksList.Any() ? (decimal)tasksList.Count(t => t.Status == Core.Enums.TaskStatus.Completed) / tasksList.Count * 100 : 0,
            RecentProjects = _mapper.Map<List<ProjectProgressDto>>(projectsList.OrderByDescending(p => p.CreatedAt).Take(5)),
            TasksByStatus = Enum.GetValues<Core.Enums.TaskStatus>().Select(status => new TaskStatsByStatus
            {
                Status = (Core.Enums.TaskStatus)status,
                Count = tasksList.Count(t => t.Status == status),
                Percentage = tasksList.Any() ? (decimal)tasksList.Count(t => t.Status == status) / tasksList.Count * 100 : 0
            }).ToList(),
            TasksByPriority = Enum.GetValues<TaskPriority>().Select(priority => new TaskStatsByPriority
            {
                Priority = priority,
                Count = tasksList.Count(t => t.Priority == priority),
                Percentage = tasksList.Any() ? (decimal)tasksList.Count(t => t.Priority == priority) / tasksList.Count * 100 : 0
            }).ToList()
        };

        return dashboard;
    }

    public async Task<ProjectProgressDto> GetProjectProgressAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        var project = await _unitOfWork.Projects.GetProjectWithTasksAsync(projectId, cancellationToken)
            ?? throw new NotFoundException("Project", projectId);

        var tasksList = project.Tasks.ToList();

        return new ProjectProgressDto
        {
            ProjectId = project.Id,
            ProjectName = project.Name,
            Status = project.Status,
            StartDate = project.StartDate,
            EndDate = project.EndDate,
            TotalTasks = tasksList.Count,
            CompletedTasks = tasksList.Count(t => t.Status == Core.Enums.TaskStatus.Completed),
            InProgressTasks = tasksList.Count(t => t.Status == Core.Enums.TaskStatus.InProgress),
            OverdueTasks = tasksList.Count(t => t.IsOverdue),
            CompletionPercentage = tasksList.Any() ? (decimal)tasksList.Count(t => t.Status == Core.Enums.TaskStatus.Completed) / tasksList.Count * 100 : 0,
            TotalEstimatedHours = tasksList.Sum(t => t.EstimatedHours ?? 0),
            TotalActualHours = tasksList.Sum(t => t.ActualHours ?? 0),
            IsOnTrack = !project.IsOverdue && tasksList.Count(t => t.IsOverdue) == 0,
            IsOverdue = project.IsOverdue,
            DaysRemaining = project.EndDate.HasValue ? (project.EndDate.Value.Date - DateTime.UtcNow.Date).Days : 0
        };
    }

    public async Task<UserProductivityDto> GetUserProductivityAsync(Guid userId, ReportFilterParams filterParams, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken)
            ?? throw new NotFoundException("User", userId);

        var assignments = await _unitOfWork.TaskAssignments.GetAssignmentsByUserAsync(userId, cancellationToken);
        var assignmentsList = assignments.ToList();

        var completedAssignments = assignmentsList.Where(a => a.CompletedDate.HasValue).ToList();
        var avgCompletionTime = completedAssignments.Any()
            ? (decimal)completedAssignments.Average(a => a.DaysToComplete)
            : 0;

        var userTasks = await _unitOfWork.Tasks.GetTasksByUserAsync(userId, cancellationToken);
        var userTasksList = userTasks.ToList();

        return new UserProductivityDto
        {
            UserId = user.Id,
            UserName = user.FullName,
            Email = user.Email,
            Role = user.Role,
            TotalAssignedTasks = assignmentsList.Count,
            CompletedTasks = completedAssignments.Count,
            InProgressTasks = assignmentsList.Count(a => !a.CompletedDate.HasValue),
            OverdueTasks = userTasksList.Count(t => t.IsOverdue),
            CompletionRate = assignmentsList.Any()
                ? (decimal)completedAssignments.Count / assignmentsList.Count * 100
                : 0,
            AverageCompletionTime = avgCompletionTime,
            TotalHoursWorked = userTasksList.Sum(t => t.ActualHours ?? 0),
            ProjectsInvolved = userTasksList.Select(t => t.ProjectId).Distinct().Count(),
            LastActivityDate = user.LastLoginAt,
            TaskBreakdown = Enum.GetValues<Core.Enums.TaskStatus>().Select(status => new UserTaskBreakdown
            {
                Status = status,
                Count = userTasksList.Count(t => t.Status == status)
            }).ToList()
        };
    }


    public async Task<TaskStatisticsDto> GetTaskStatisticsAsync(ReportFilterParams filterParams, CancellationToken cancellationToken = default)
    {
        // Fetch all tasks including their Project
        var tasks = await _unitOfWork.Tasks.GetAllIncludingProjectAsync(cancellationToken);
        var tasksList = tasks.ToList();

        // Apply filters if provided
        if (filterParams.ProjectId.HasValue)
            tasksList = tasksList.Where(t => t.ProjectId == filterParams.ProjectId.Value).ToList();

        if (filterParams.StartDate.HasValue)
            tasksList = tasksList.Where(t => t.CreatedAt >= filterParams.StartDate.Value).ToList();

        if (filterParams.EndDate.HasValue)
            tasksList = tasksList.Where(t => t.CreatedAt <= filterParams.EndDate.Value).ToList();

        // Tasks that are completed and have a completion date
        var completedTasks = tasksList
            .Where(t => t.Status == Core.Enums.TaskStatus.Completed && t.CompletedDate.HasValue)
            .ToList();

        // Average completion time in days
        var avgCompletionTime = completedTasks.Any()
            ? completedTasks.Average(t => (t.CompletedDate!.Value - t.CreatedAt).TotalDays)
            : 0;

        // Prepare TaskStatisticsDto
        return new TaskStatisticsDto
        {
            TotalTasks = tasksList.Count,
            CompletedTasks = completedTasks.Count,
            InProgressTasks = tasksList.Count(t => t.Status == Core.Enums.TaskStatus.InProgress),
            NewTasks = tasksList.Count(t => t.Status == Core.Enums.TaskStatus.New),
            OverdueTasks = tasksList.Count(t => t.IsOverdue),
            CompletionRate = tasksList.Any() ? (decimal)completedTasks.Count / tasksList.Count * 100 : 0,
            AverageCompletionTime = (decimal)avgCompletionTime,
            TasksByStatus = Enum.GetValues<Core.Enums.TaskStatus>().Select(status => new TaskStatsByStatus
            {
                Status = status,
                Count = tasksList.Count(t => t.Status == status),
                Percentage = tasksList.Any() ? (decimal)tasksList.Count(t => t.Status == status) / tasksList.Count * 100 : 0
            }).ToList(),
            TasksByPriority = Enum.GetValues<TaskPriority>().Select(priority => new TaskStatsByPriority
            {
                Priority = priority,
                Count = tasksList.Count(t => t.Priority == priority),
                Percentage = tasksList.Any() ? (decimal)tasksList.Count(t => t.Priority == priority) / tasksList.Count * 100 : 0
            }).ToList(),
            TasksByProject = tasksList
                .Where(t => t.Project != null)
                .GroupBy(t => new { t.ProjectId, t.Project.Name })
                .Select(g => new TaskStatsByProject
                {
                    ProjectId = g.Key.ProjectId,
                    ProjectName = g.Key.Name,
                    TotalTasks = g.Count(),
                    CompletedTasks = g.Count(t => t.Status == Core.Enums.TaskStatus.Completed),
                    CompletionPercentage = g.Count() == 0 ? 0 : (decimal)g.Count(t => t.Status == Core.Enums.TaskStatus.Completed) / g.Count() * 100
                }).ToList(),
            DailyStats = GenerateDailyStats(tasksList, filterParams)
        };
    }

    public async Task<IEnumerable<ProjectProgressDto>> GetAllProjectsProgressAsync(ReportFilterParams filterParams, CancellationToken cancellationToken = default)
    {
        var projects = await _unitOfWork.Projects.GetAllAsync(cancellationToken);
        var projectsList = projects.ToList();

        // Apply filtering based on filterParams
        if (filterParams.ProjectId.HasValue)
            projectsList = projectsList.Where(p => p.Id == filterParams.ProjectId.Value).ToList();

        if (filterParams.StartDate.HasValue)
            projectsList = projectsList.Where(p => p.CreatedAt >= filterParams.StartDate.Value).ToList();

        if (filterParams.EndDate.HasValue)
            projectsList = projectsList.Where(p => p.CreatedAt <= filterParams.EndDate.Value).ToList();

        var progressList = new List<ProjectProgressDto>();

        foreach (var project in projectsList)
        {
            var progress = await GetProjectProgressAsync(project.Id, cancellationToken);
            progressList.Add(progress);
        }

        return progressList;
    }

    public async Task<IEnumerable<UserProductivityDto>> GetTeamProductivityAsync(ReportFilterParams filterParams, CancellationToken cancellationToken = default)
    {
        var users = await _unitOfWork.Users.GetActiveUsersAsync(cancellationToken);
        var productivityList = new List<UserProductivityDto>();

        foreach (var user in users)
        {
            var productivity = await GetUserProductivityAsync(user.Id, filterParams, cancellationToken);
            productivityList.Add(productivity);
        }

        return productivityList.OrderByDescending(p => p.CompletionRate);
    }

    private static List<DailyTaskStats> GenerateDailyStats(List<Core.Entities.TaskItem> tasks, ReportFilterParams filterParams)
    {
        var startDate = filterParams.StartDate ?? DateTime.UtcNow.AddDays(-30);
        var endDate = filterParams.EndDate ?? DateTime.UtcNow;

        var dailyStats = new List<DailyTaskStats>();

        for (var date = startDate.Date; date <= endDate.Date; date = date.AddDays(1))
        {
            dailyStats.Add(new DailyTaskStats
            {
                Date = date,
                TasksCreated = tasks.Count(t => t.CreatedAt.Date == date),
                TasksCompleted = tasks.Count(t => t.CompletedDate.HasValue && t.CompletedDate.Value.Date == date),
                TasksInProgress = tasks.Count(t => t.Status == Core.Enums.TaskStatus.InProgress && t.CreatedAt.Date <= date)
            });
        }

        return dailyStats;
    }
}