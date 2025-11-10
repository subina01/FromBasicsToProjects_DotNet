using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement.Application.DTOs.Task;

public class ReviewDueDateRequestDto
{
    public bool Approved { get; set; }
    public string? ReviewNotes { get; set; }
}