using TaskManagement.Core.Enums;

namespace TaskManagement.Application.DTOs.Report;

public class TaskStatsByPriority
{
    public TaskPriority Priority { get; set; }
    public int Count { get; set; }
    public decimal Percentage { get; set; }
}
