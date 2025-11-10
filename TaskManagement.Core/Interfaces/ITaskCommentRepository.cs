using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Core.Entities;

namespace TaskManagement.Core.Interfaces;


/// <summary>
/// Task comment repository interface with comment-specific operations
/// </summary>
public interface ITaskCommentRepository : IBaseRepository<TaskComment>
{
    Task<IEnumerable<TaskComment>> GetCommentsByTaskAsync(Guid taskId, CancellationToken cancellationToken = default);
    Task<IEnumerable<TaskComment>> GetCommentsByUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<TaskComment>> GetRepliesAsync(Guid parentCommentId, CancellationToken cancellationToken = default);
    Task<TaskComment?> GetCommentWithRepliesAsync(Guid commentId, CancellationToken cancellationToken = default);
    Task<int> GetCommentCountByTaskAsync(Guid taskId, CancellationToken cancellationToken = default);
}
