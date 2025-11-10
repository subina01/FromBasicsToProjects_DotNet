namespace TaskManagement.Application.DTOs.Report;

public class UserTaskBreakdown
{
    public Core.Enums.TaskStatus Status { get; set; }
    public int Count { get; set; }
}