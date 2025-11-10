using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;

namespace TaskManagement.Core.Interfaces;


/// <summary>
/// Task repository interface with task-specific operations
/// </summary>
public interface ITaskRepository : IBaseRepository<TaskItem>
{
    Task<TaskItem?> GetTaskWithDetailsAsync(Guid taskId, CancellationToken cancellationToken = default);
    Task<TaskItem?> GetTaskWithAssignmentsAsync(Guid taskId, CancellationToken cancellationToken = default);
    Task<TaskItem?> GetTaskWithCommentsAsync(Guid taskId, CancellationToken cancellationToken = default);
    Task<IEnumerable<TaskItem>> GetTasksByProjectAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<IEnumerable<TaskItem>> GetTasksByStatusAsync(Enums.TaskStatus status, CancellationToken cancellationToken = default);
    Task<IEnumerable<TaskItem>> GetTasksByPriorityAsync(TaskPriority priority, CancellationToken cancellationToken = default);
    Task<IEnumerable<TaskItem>> GetTasksByUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<TaskItem>> GetOverdueTasksAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<TaskItem>> GetUpcomingTasksAsync(int days, CancellationToken cancellationToken = default);
    Task<IEnumerable<TaskItem>> GetUnassignedTasksAsync(Guid? projectId = null, CancellationToken cancellationToken = default);
    Task<int> GetTaskCountByStatusAsync(Guid projectId, Enums.TaskStatus status, CancellationToken cancellationToken = default);
    Task<IEnumerable<TaskItem>> SearchTasksAsync(string searchTerm, CancellationToken cancellationToken = default);

    Task<IEnumerable<TaskItem>> GetAllIncludingProjectAsync(CancellationToken cancellationToken = default);
}