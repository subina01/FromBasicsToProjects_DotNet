using System.ComponentModel.DataAnnotations;
using TaskManagement.Core.Enums;

namespace TaskManagement.MVC.ViewModels.Task;

public class TaskCreateEditViewModel
{
    public Guid? TaskId { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Project is required")]
    public Guid ProjectId { get; set; }

    [Required(ErrorMessage = "Status is required")]
    public Core.Enums.TaskStatus Status { get; set; } = Core.Enums.TaskStatus.New;

    [Required(ErrorMessage = "Priority is required")]
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    [DataType(DataType.Date)]
    public DateTime? DueDate { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Hours must be positive")]
    public decimal? ActualHours { get; set; }

    [Range(0, 100, ErrorMessage = "Progress must be between 0 and 100")]
    public int ProgressPercentage { get; set; } = 0;

    public TaskTag? Tags { get; set; }
}
