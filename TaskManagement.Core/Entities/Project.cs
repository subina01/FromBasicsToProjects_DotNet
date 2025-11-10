using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement.Core.Entities;


/// <summary>
/// Project entity representing a project in the system
/// </summary>
public class Project : BaseEntity
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public Enums.ProjectStatus Status { get; set; } = Enums.ProjectStatus.Planning;
    public Guid CreatedById { get; set; }
    public decimal? Budget { get; set; }
    public string? ClientName { get; set; }

    // Navigation properties
    public virtual User CreatedBy { get; set; } = null!;
    public virtual ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();

    // Computed properties
    public bool IsOverdue => EndDate.HasValue && EndDate.Value < DateTime.UtcNow && Status != Enums.ProjectStatus.Completed;
    public int TotalTasks => Tasks?.Count ?? 0;
    public int CompletedTasks => Tasks?.Count(t => t.Status == Enums.TaskStatus.Completed) ?? 0;
    public decimal CompletionPercentage => TotalTasks > 0 ? (decimal)CompletedTasks / TotalTasks * 100 : 0;
}
