using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement.Application.DTOs.Report;

public class DashboardDto
{
    public int TotalProjects { get; set; }
    public int ActiveProjects { get; set; }
    public int CompletedProjects { get; set; }
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int InProgressTasks { get; set; }
    public int OverdueTasks { get; set; }
    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
    public decimal OverallCompletionRate { get; set; }
    public List<ProjectProgressDto> RecentProjects { get; set; } = new();
    public List<TaskStatsByStatus> TasksByStatus { get; set; } = new();
    public List<TaskStatsByPriority> TasksByPriority { get; set; } = new();
}
