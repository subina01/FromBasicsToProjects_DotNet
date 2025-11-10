using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Core.Enums;

namespace TaskManagement.Application.DTOs.Project;

public class UpdateProjectDto
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public DateTime? StartDate { get; set; }
    public ProjectStatus? Status { get; set; }
    public decimal? Budget { get; set; }
    public string? ClientName { get; set; }
}
