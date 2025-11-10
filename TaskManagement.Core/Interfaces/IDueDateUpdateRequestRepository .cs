using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Core.Entities;

namespace TaskManagement.Core.Interfaces;

/// <summary>
/// Due date update request repository interface
/// </summary>
public interface IDueDateUpdateRequestRepository : IBaseRepository<DueDateUpdateRequest>
{
    Task<IEnumerable<DueDateUpdateRequest>> GetPendingRequestsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<DueDateUpdateRequest>> GetRequestsByTaskAsync(Guid taskId, CancellationToken cancellationToken = default);
    Task<IEnumerable<DueDateUpdateRequest>> GetRequestsByUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<DueDateUpdateRequest?> GetRequestWithDetailsAsync(Guid requestId, CancellationToken cancellationToken = default);
}
