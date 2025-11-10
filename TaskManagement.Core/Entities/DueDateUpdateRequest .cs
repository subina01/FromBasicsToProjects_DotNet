using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Core.Enums;

namespace TaskManagement.Core.Entities;

/// <summary>
/// Due date update request entity
/// </summary>
public class DueDateUpdateRequest : BaseEntity
{
    public Guid TaskId { get; set; }
    public Guid RequestedById { get; set; }
    public DateTime CurrentDueDate { get; set; }
    public DateTime RequestedDueDate { get; set; }
    public string? Reason { get; set; }
    public DueDateRequestStatus Status { get; set; } = DueDateRequestStatus.Pending;
    public Guid? ReviewedById { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? ReviewNotes { get; set; }

    // Navigation properties
    public virtual TaskItem Task { get; set; } = null!;
    public virtual User? RequestedBy { get; set; } = null!;
    public virtual User? ReviewedBy { get; set; }
}
