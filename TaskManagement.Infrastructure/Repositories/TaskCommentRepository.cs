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

public class TaskCommentRepository : BaseRepository<TaskComment>, ITaskCommentRepository
{
    public TaskCommentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<TaskComment>> GetCommentsByTaskAsync(
        Guid taskId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(tc => tc.User)
            .Include(tc => tc.Replies)
                .ThenInclude(r => r.User)
            .Where(tc => tc.TaskId == taskId && tc.ParentCommentId == null)
            .OrderByDescending(tc => tc.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TaskComment>> GetCommentsByUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(tc => tc.Task)
                .ThenInclude(t => t.Project)
            .Where(tc => tc.UserId == userId)
            .OrderByDescending(tc => tc.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TaskComment>> GetRepliesAsync(
        Guid parentCommentId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(tc => tc.User)
            .Where(tc => tc.ParentCommentId == parentCommentId)
            .OrderBy(tc => tc.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<TaskComment?> GetCommentWithRepliesAsync(
        Guid commentId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(tc => tc.User)
            .Include(tc => tc.Replies)
                .ThenInclude(r => r.User)
            .FirstOrDefaultAsync(tc => tc.Id == commentId, cancellationToken);
    }

    public async Task<int> GetCommentCountByTaskAsync(
        Guid taskId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(tc => tc.TaskId == taskId)
            .CountAsync(cancellationToken);
    }
}