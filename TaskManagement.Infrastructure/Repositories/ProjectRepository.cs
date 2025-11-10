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

public class ProjectRepository : BaseRepository<Project>, IProjectRepository
{
    public ProjectRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Project?> GetProjectWithTasksAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(p => p.Tasks)
            .Include(p => p.CreatedBy)
            .FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken);
    }

    public async Task<Project?> GetProjectWithDetailsAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(p => p.CreatedBy)
            .Include(p => p.Tasks)
                .ThenInclude(t => t.TaskAssignments)
            .FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken);
    }

    public async Task<IEnumerable<Project>> GetProjectsByStatusAsync(
        ProjectStatus status,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(p => p.CreatedBy)
            .Where(p => p.Status == status)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Project>> GetProjectsByUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(p => p.CreatedBy)
            .Where(p => p.CreatedById == userId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Project>> GetActiveProjectsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(p => p.CreatedBy)
            .Where(p => p.Status == ProjectStatus.Active || p.Status == ProjectStatus.Planning)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Project>> GetOverdueProjectsAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        return await _dbSet
            .Include(p => p.CreatedBy)
            .Where(p => p.EndDate.HasValue &&
                       p.EndDate.Value < now &&
                       p.Status != ProjectStatus.Completed)
            .OrderBy(p => p.EndDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> IsProjectNameUniqueAsync(
        string name,
        Guid? excludeProjectId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(p => p.Name.ToLower() == name.ToLower());

        if (excludeProjectId.HasValue)
            query = query.Where(p => p.Id != excludeProjectId.Value);

        return !await query.AnyAsync(cancellationToken);
    }

    public async Task<int> GetTotalTaskCountAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
            .Where(t => t.ProjectId == projectId)
            .CountAsync(cancellationToken);
    }

    public async Task<int> GetCompletedTaskCountAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
            .Where(t => t.ProjectId == projectId && t.Status == Core.Enums.TaskStatus.Completed)
            .CountAsync(cancellationToken);
    }
}