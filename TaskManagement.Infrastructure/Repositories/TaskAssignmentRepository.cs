using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Interfaces;
using TaskManagement.Infrastructure.Data;

namespace TaskManagement.Infrastructure.Repositories;

public class TaskAssignmentRepository : BaseRepository<TaskAssignment>, ITaskAssignmentRepository
{
    public TaskAssignmentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<TaskAssignment?> GetActiveAssignmentAsync(
        Guid taskId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(ta => ta.User)
            .Include(ta => ta.Task)
            .Include(ta => ta.AssignedBy)
            .FirstOrDefaultAsync(ta => ta.TaskId == taskId &&
                                      ta.UserId == userId &&
                                      !ta.CompletedDate.HasValue,
                                cancellationToken);
    }

    public async Task<IEnumerable<TaskAssignment>> GetAssignmentsByTaskAsync(
        Guid taskId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(ta => ta.User)
            .Include(ta => ta.AssignedBy)
            .Where(ta => ta.TaskId == taskId)
            .OrderByDescending(ta => ta.AssignedDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TaskAssignment>> GetAssignmentsByUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(ta => ta.Task)
                .ThenInclude(t => t.Project)
            .Include(ta => ta.AssignedBy)
            .Where(ta => ta.UserId == userId)
            .OrderByDescending(ta => ta.AssignedDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TaskAssignment>> GetActiveAssignmentsByUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(ta => ta.Task)
                .ThenInclude(t => t.Project)
            .Include(ta => ta.AssignedBy)
            .Where(ta => ta.UserId == userId && !ta.CompletedDate.HasValue)
            .OrderBy(ta => ta.Task.DueDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TaskAssignment>> GetCompletedAssignmentsByUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(ta => ta.Task)
                .ThenInclude(t => t.Project)
            .Include(ta => ta.AssignedBy)
            .Where(ta => ta.UserId == userId && ta.CompletedDate.HasValue)
            .OrderByDescending(ta => ta.CompletedDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> IsTaskAssignedToUserAsync(
        Guid taskId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AnyAsync(ta => ta.TaskId == taskId &&
                           ta.UserId == userId &&
                           !ta.CompletedDate.HasValue,
                     cancellationToken);
    }

    public async Task<int> GetUserWorkloadAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(ta => ta.UserId == userId && !ta.CompletedDate.HasValue)
            .CountAsync(cancellationToken);
    }

    public async Task CompleteAssignmentAsync(Guid assignmentId, CancellationToken cancellationToken = default)
    {
        var assignment = await GetByIdAsync(assignmentId, cancellationToken);
        if (assignment != null && !assignment.CompletedDate.HasValue)
        {
            assignment.CompletedDate = DateTime.UtcNow;
            await UpdateAsync(assignment, cancellationToken);
        }
    }
}