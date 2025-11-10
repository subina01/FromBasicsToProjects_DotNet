using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement.Application.DTOs.Task;

public class CreateTaskCommentDto
{
    public Guid TaskId { get; set; }
    public required string Comment { get; set; }
    public Guid? ParentCommentId { get; set; }
}
