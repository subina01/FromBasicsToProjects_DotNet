namespace TaskManagement.Application.DTOs.Report;

public class DailyTaskStats
{
    public DateTime Date { get; set; }
    public int TasksCreated { get; set; }
    public int TasksCompleted { get; set; }
    public int TasksInProgress { get; set; }
}