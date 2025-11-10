using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Application.DTOs.Report;

namespace TaskManagement.Application.Interfaces;

/// <summary>
/// Report service interface
/// </summary>
public interface IReportService
{
    Task<DashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default);
    Task<ProjectProgressDto> GetProjectProgressAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<UserProductivityDto> GetUserProductivityAsync(Guid userId, ReportFilterParams filterParams, CancellationToken cancellationToken = default);
    Task<TaskStatisticsDto> GetTaskStatisticsAsync(ReportFilterParams filterParams, CancellationToken cancellationToken = default);
    Task<IEnumerable<ProjectProgressDto>> GetAllProjectsProgressAsync(ReportFilterParams filterParams, CancellationToken cancellationToken = default);
    Task<IEnumerable<UserProductivityDto>> GetTeamProductivityAsync(ReportFilterParams filterParams, CancellationToken cancellationToken = default);
}
