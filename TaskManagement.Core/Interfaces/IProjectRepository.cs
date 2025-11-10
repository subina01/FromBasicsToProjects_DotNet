using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;

namespace TaskManagement.Core.Interfaces;

/// <summary>
/// Project repository interface with project-specific operations
/// </summary>
public interface IProjectRepository : IBaseRepository<Project>
{
    Task<Project?> GetProjectWithTasksAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<Project?> GetProjectWithDetailsAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Project>> GetProjectsByStatusAsync(ProjectStatus status, CancellationToken cancellationToken = default);
    Task<IEnumerable<Project>> GetProjectsByUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Project>> GetActiveProjectsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Project>> GetOverdueProjectsAsync(CancellationToken cancellationToken = default);
    Task<bool> IsProjectNameUniqueAsync(string name, Guid? excludeProjectId = null, CancellationToken cancellationToken = default);
    Task<int> GetTotalTaskCountAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<int> GetCompletedTaskCountAsync(Guid projectId, CancellationToken cancellationToken = default);
}
