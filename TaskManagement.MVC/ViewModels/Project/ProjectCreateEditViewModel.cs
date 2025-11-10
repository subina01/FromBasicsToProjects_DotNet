using System.ComponentModel.DataAnnotations;
using TaskManagement.Core.Enums;

namespace TaskManagement.MVC.ViewModels.Project;

public class ProjectCreateEditViewModel
{
    public Guid? ProjectId { get; set; }

    [Required(ErrorMessage = "Project name is required")]
    [StringLength(200, ErrorMessage = "Name cannot exceed 200 characters")]
    public string Name { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Start date is required")]
    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; } = DateTime.Now;

    [DataType(DataType.Date)]
    public DateTime? EndDate { get; set; }

    [Required(ErrorMessage = "Status is required")]
    public ProjectStatus Status { get; set; } = ProjectStatus.Planning;

    [Range(0, double.MaxValue, ErrorMessage = "Budget must be a positive number")]
    public decimal? Budget { get; set; }

    [StringLength(100, ErrorMessage = "Client name cannot exceed 100 characters")]
    public string? ClientName { get; set; }
}
