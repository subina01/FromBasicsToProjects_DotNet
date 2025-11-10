using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Core.Enums;

namespace TaskManagement.Core.Entities;

/// <summary>
/// TaskItem entity representing a task in the system
/// Named TaskItem to avoid conflict with System.Threading.Tasks.Task
/// </summary>
public class TaskItem : BaseEntity
{
    public required string Title { get; set; }
    public string? Description { get; set; }
    public Guid ProjectId { get; set; }
    public Enums.TaskStatus Status { get; set; } = Enums.TaskStatus.New;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime? DueDate { get; set; }
    public decimal? EstimatedHours { get; set; }
    public decimal? ActualHours { get; set; }
    public Guid CreatedById { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public int? ProgressPercentage { get; set; } = 0;
    public TaskTag? Tags { get; set; }

    // Navigation properties
    public virtual Project Project { get; set; } = null!;
    public virtual User CreatedBy { get; set; } = null!;
    public virtual ICollection<TaskAssignment> TaskAssignments { get; set; } = new List<TaskAssignment>();
    public virtual ICollection<TaskComment> TaskComments { get; set; } = new List<TaskComment>();

    // Computed properties
    public bool IsOverdue => DueDate.HasValue && DueDate.Value < DateTime.UtcNow && Status != Enums.TaskStatus.Completed;
    public bool IsAssigned => TaskAssignments?.Any(ta => ta.CompletedDate == null) ?? false;
    public int DaysRemaining => DueDate.HasValue ? (DueDate.Value.Date - DateTime.UtcNow.Date).Days : 0;
    public void CalculateEstimatedHours()
    {
        if (StartDate.HasValue && DueDate.HasValue)
        {
            var totalDays = (DueDate.Value - StartDate.Value).TotalDays;
            // Assuming 8 working hours per day
            EstimatedHours = (decimal)(totalDays * 8);
        }
    }
}
