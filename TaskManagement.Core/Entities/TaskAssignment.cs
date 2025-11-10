using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement.Core.Entities;


/// <summary>
/// TaskAssignment entity representing the assignment of tasks to users
/// </summary>
public class TaskAssignment : BaseEntity
{
    public Guid TaskId { get; set; }
    public Guid UserId { get; set; }
    public DateTime AssignedDate { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedDate { get; set; }
    public string? Notes { get; set; }
    public Guid AssignedById { get; set; }

    // Navigation properties
    public virtual TaskItem Task { get; set; } = null!;
    public virtual User User { get; set; } = null!;
    public virtual User AssignedBy { get; set; } = null!;

    // Computed properties
    public bool IsCompleted => CompletedDate.HasValue;
    public int DaysToComplete => CompletedDate.HasValue
        ? (CompletedDate.Value.Date - AssignedDate.Date).Days
        : (DateTime.UtcNow.Date - AssignedDate.Date).Days;
}