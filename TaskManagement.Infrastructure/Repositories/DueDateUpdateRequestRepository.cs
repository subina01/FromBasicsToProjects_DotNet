using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;
using TaskManagement.Core.Interfaces;
using TaskManagement.Infrastructure.Data;

namespace TaskManagement.Infrastructure.Repositories;

public class DueDateUpdateRequestRepository : BaseRepository<DueDateUpdateRequest>, IDueDateUpdateRequestRepository
{
    public DueDateUpdateRequestRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<DueDateUpdateRequest>> GetPendingRequestsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(r => r.Task)
            .Include(r => r.RequestedBy)
            .Where(r => r.Status == DueDateRequestStatus.Pending)
            .OrderBy(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<DueDateUpdateRequest>> GetRequestsByTaskAsync(Guid taskId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(r => r.RequestedBy)
            .Include(r => r.ReviewedBy)
            .Where(r => r.TaskId == taskId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<DueDateUpdateRequest>> GetRequestsByUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(r => r.Task)
            .Include(r => r.ReviewedBy)
            .Where(r => r.RequestedById == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<DueDateUpdateRequest?> GetRequestWithDetailsAsync(Guid requestId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(r => r.Task)
            .Include(r => r.RequestedBy)
            .Include(r => r.ReviewedBy)
            .FirstOrDefaultAsync(r => r.Id == requestId, cancellationToken);
    }
}
