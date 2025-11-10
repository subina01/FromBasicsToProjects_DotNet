using TaskManagement.Application.DTOs.Project;

namespace TaskManagement.MVC.ViewModels.Project;

public class ProjectIndexViewModel
{
    public IEnumerable<ProjectDto> Projects { get; set; } = new List<ProjectDto>();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public ProjectFilterParams FilterParams { get; set; } = new();
}
