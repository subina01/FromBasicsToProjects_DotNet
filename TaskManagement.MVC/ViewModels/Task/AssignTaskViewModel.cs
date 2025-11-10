using System.ComponentModel.DataAnnotations;

namespace TaskManagement.MVC.ViewModels.Task;

public class AssignTaskViewModel
{
    public Guid TaskId { get; set; }
    public string TaskTitle { get; set; } = string.Empty;

    [Required(ErrorMessage = "User is required")]
    public Guid UserId { get; set; }

    [StringLength(1000, ErrorMessage = "Notes cannot exceed 1000 characters")]
    public string? Notes { get; set; }
}
