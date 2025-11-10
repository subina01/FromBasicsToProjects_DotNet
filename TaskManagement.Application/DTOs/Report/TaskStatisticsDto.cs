using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement.Application.DTOs.Report;

public class TaskStatisticsDto
{
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int InProgressTasks { get; set; }
    public int NewTasks { get; set; }
    public int OverdueTasks { get; set; }
    public decimal CompletionRate { get; set; }
    public decimal AverageCompletionTime { get; set; }
    public List<TaskStatsByStatus> TasksByStatus { get; set; } = new();
    public List<TaskStatsByPriority> TasksByPriority { get; set; } = new();
    public List<TaskStatsByProject> TasksByProject { get; set; } = new();
    public List<DailyTaskStats> DailyStats { get; set; } = new();
}
