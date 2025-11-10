using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement.Application.DTOs.Project;

public class UpdateProjectEndDateDto
{
    public DateTime EndDate { get; set; }
    public string? Reason { get; set; }
}
