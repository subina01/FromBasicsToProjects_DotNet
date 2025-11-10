using TaskManagement.Application.DTOs.Task;

namespace TaskManagement.MVC.ViewModels.Task;

public class TaskIndexViewModel
{
    public IEnumerable<TaskDto> Tasks { get; set; } = new List<TaskDto>();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public TaskFilterParams FilterParams { get; set; } = new();
}
