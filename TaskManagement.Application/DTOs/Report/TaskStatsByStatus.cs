namespace TaskManagement.Application.DTOs.Report;

public class TaskStatsByStatus
{
    public Core.Enums.TaskStatus Status { get; set; }
    public int Count { get; set; }
    public decimal Percentage { get; set; }
}
