using System.ComponentModel.DataAnnotations;

namespace TaskManagement.MVC.ViewModels.Task;

public class RequestDueDateUpdateViewModel
{
    public Guid TaskId { get; set; }

    [Required(ErrorMessage = "Requested due date is required")]
    [DataType(DataType.Date)]
    public DateTime RequestedDueDate { get; set; }

    [StringLength(1000, ErrorMessage = "Reason cannot exceed 1000 characters")]
    public string? Reason { get; set; }
}