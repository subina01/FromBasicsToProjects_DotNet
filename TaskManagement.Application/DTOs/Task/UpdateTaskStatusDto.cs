using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement.Application.DTOs.Task;

public class UpdateTaskStatusDto
{
    public Core.Enums.TaskStatus? Status { get; set; }
    public int? ProgressPercentage { get; set; }
    public decimal? ActualHours { get; set; }
}
