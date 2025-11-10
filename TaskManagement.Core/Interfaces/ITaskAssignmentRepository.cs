using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Core.Entities;

namespace TaskManagement.Core.Interfaces;

/// <summary>
/// Task assignment repository interface with assignment-specific operations
/// </summary>
public interface ITaskAssignmentRepository : IBaseRepository<TaskAssignment>
{
    Task<TaskAssignment?> GetActiveAssignmentAsync(Guid taskId, Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<TaskAssignment>> GetAssignmentsByTaskAsync(Guid taskId, CancellationToken cancellationToken = default);
    Task<IEnumerable<TaskAssignment>> GetAssignmentsByUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<TaskAssignment>> GetActiveAssignmentsByUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<TaskAssignment>> GetCompletedAssignmentsByUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<bool> IsTaskAssignedToUserAsync(Guid taskId, Guid userId, CancellationToken cancellationToken = default);
    Task<int> GetUserWorkloadAsync(Guid userId, CancellationToken cancellationToken = default);
    Task CompleteAssignmentAsync(Guid assignmentId, CancellationToken cancellationToken = default);
}
