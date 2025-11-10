using Microsoft.EntityFrameworkCore;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;
using TaskManagement.Core.Interfaces;
using TaskManagement.Infrastructure.Data;

namespace TaskManagement.Infrastructure.Repositories;

public class TaskRepository : BaseRepository<TaskItem>, ITaskRepository
{
    public TaskRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<TaskItem?> GetTaskWithDetailsAsync(Guid taskId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(t => t.Project)
            .Include(t => t.CreatedBy)
            .Include(t => t.TaskAssignments)
                .ThenInclude(ta => ta.User)
            .Include(t => t.TaskAssignments)
                .ThenInclude(ta => ta.AssignedBy)
            .Include(t => t.TaskComments)
                .ThenInclude(tc => tc.User)
            .FirstOrDefaultAsync(t => t.Id == taskId, cancellationToken);
    }
    public async Task<IEnumerable<TaskItem>> GetAllIncludingProjectAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
            .Include(t => t.Project) 
            .ToListAsync(cancellationToken);
    }
    public async Task<TaskItem?> GetTaskWithAssignmentsAsync(Guid taskId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(t => t.TaskAssignments)
                .ThenInclude(ta => ta.User)
            .Include(t => t.TaskAssignments)
                .ThenInclude(ta => ta.AssignedBy)
            .FirstOrDefaultAsync(t => t.Id == taskId, cancellationToken);
    }

    public async Task<TaskItem?> GetTaskWithCommentsAsync(Guid taskId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(t => t.TaskComments)
                .ThenInclude(tc => tc.User)
            .Include(t => t.TaskComments)
                .ThenInclude(tc => tc.Replies)
            .FirstOrDefaultAsync(t => t.Id == taskId, cancellationToken);
    }

    public async Task<IEnumerable<TaskItem>> GetTasksByProjectAsync(
        Guid projectId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(t => t.Project)
            .Include(t => t.CreatedBy)
            .Where(t => t.ProjectId == projectId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TaskItem>> GetTasksByStatusAsync(
        Core.Enums.TaskStatus status,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(t => t.Project)
            .Include(t => t.CreatedBy)
            .Where(t => t.Status == status)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TaskItem>> GetTasksByPriorityAsync(
        TaskPriority priority,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(t => t.Project)
            .Include(t => t.CreatedBy)
            .Where(t => t.Priority == priority)
            .OrderBy(t => t.DueDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TaskItem>> GetTasksByUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(t => t.Project)
            .Include(t => t.CreatedBy)
            .Include(t => t.TaskAssignments)
            .Where(t => t.TaskAssignments.Any(ta => ta.UserId == userId && !ta.CompletedDate.HasValue))
            .OrderBy(t => t.DueDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TaskItem>> GetOverdueTasksAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        return await _dbSet
            .Include(t => t.Project)
            .Include(t => t.CreatedBy)
            .Where(t => t.DueDate.HasValue &&
                       t.DueDate.Value < now &&
                       t.Status != Core.Enums.TaskStatus.Completed)
            .OrderBy(t => t.DueDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TaskItem>> GetUpcomingTasksAsync(
        int days,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var endDate = now.AddDays(days);

        return await _dbSet
            .Include(t => t.Project)
            .Include(t => t.CreatedBy)
            .Where(t => t.DueDate.HasValue &&
                       t.DueDate.Value >= now &&
                       t.DueDate.Value <= endDate &&
                       t.Status != Core.Enums.TaskStatus.Completed)
            .OrderBy(t => t.DueDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TaskItem>> GetUnassignedTasksAsync(
        Guid? projectId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .Include(t => t.Project)
            .Include(t => t.CreatedBy)
            .Include(t => t.TaskAssignments)
            .Where(t => !t.TaskAssignments.Any(ta => !ta.CompletedDate.HasValue));

        if (projectId.HasValue)
            query = query.Where(t => t.ProjectId == projectId.Value);

        return await query
            .OrderBy(t => t.Priority)
            .ThenBy(t => t.DueDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetTaskCountByStatusAsync(
        Guid projectId,
        Core.Enums.TaskStatus status,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(t => t.ProjectId == projectId && t.Status == status)
            .CountAsync(cancellationToken);
    }

    public async Task<IEnumerable<TaskItem>> SearchTasksAsync(
        string searchTerm,
        CancellationToken cancellationToken = default)
    {
        var lowerSearchTerm = searchTerm.ToLower();

        return await _dbSet
            .Include(t => t.Project)
            .Include(t => t.CreatedBy)
            .Where(t => t.Title.ToLower().Contains(lowerSearchTerm) ||
           (t.Description != null && t.Description.ToLower().Contains(lowerSearchTerm)) ||
           (t.Tags != null && t.Tags.Value.ToString().ToLower().Contains(lowerSearchTerm)))
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
