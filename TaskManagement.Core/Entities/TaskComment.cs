using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement.Core.Entities;


/// <summary>
/// TaskComment entity representing comments on tasks
/// </summary>
public class TaskComment : BaseEntity
{
    public Guid TaskId { get; set; }
    public Guid UserId { get; set; }
    public required string Comment { get; set; }
    public Guid? ParentCommentId { get; set; }

    // Navigation properties
    public virtual TaskItem Task { get; set; } = null!;
    public virtual User User { get; set; } = null!;
    public virtual TaskComment? ParentComment { get; set; }
    public virtual ICollection<TaskComment> Replies { get; set; } = new List<TaskComment>();

    // Computed properties
    public bool IsReply => ParentCommentId.HasValue;
}