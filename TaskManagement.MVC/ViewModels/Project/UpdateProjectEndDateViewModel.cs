using System.ComponentModel.DataAnnotations;

namespace TaskManagement.MVC.ViewModels.Project;

public class UpdateProjectEndDateViewModel
{
    public Guid ProjectId { get; set; }

    [Required(ErrorMessage = "End date is required")]
    [DataType(DataType.Date)]
    public DateTime EndDate { get; set; }

    [StringLength(1000, ErrorMessage = "Reason cannot exceed 1000 characters")]
    public string? Reason { get; set; }
}
