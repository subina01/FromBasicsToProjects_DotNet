using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Core.Enums;

namespace TaskManagement.Application.DTOs.Task;

public class UpdateTaskDto
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public Core.Enums.TaskStatus? Status { get; set; }
    public TaskPriority? Priority { get; set; }
    public decimal? ActualHours { get; set; }
    public int? ProgressPercentage { get; set; }
    public TaskTag? Tags { get; set; }
}
