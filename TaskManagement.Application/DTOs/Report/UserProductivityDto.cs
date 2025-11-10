using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Core.Enums;

namespace TaskManagement.Application.DTOs.Report;

public class UserProductivityDto
{
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public int TotalAssignedTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int InProgressTasks { get; set; }
    public int OverdueTasks { get; set; }
    public decimal CompletionRate { get; set; }
    public decimal AverageCompletionTime { get; set; }
    public decimal TotalHoursWorked { get; set; }
    public int ProjectsInvolved { get; set; }
    public DateTime? LastActivityDate { get; set; }
    public List<UserTaskBreakdown> TaskBreakdown { get; set; } = new();
}

