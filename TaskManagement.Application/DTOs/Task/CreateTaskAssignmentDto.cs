using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement.Application.DTOs.Task;

public class CreateTaskAssignmentDto
{
    public Guid TaskId { get; set; }
    public Guid UserId { get; set; }
    public string? Notes { get; set; }
}