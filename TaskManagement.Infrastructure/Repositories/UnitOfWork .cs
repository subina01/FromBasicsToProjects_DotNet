using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Core.Interfaces;
using TaskManagement.Infrastructure.Data;

namespace TaskManagement.Infrastructure.Repositories;

/// <summary>
/// Unit of Work implementation for coordinating multiple repository operations
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;

    // Repository instances
    private IUserRepository? _users;
    private IProjectRepository? _projects;
    private ITaskRepository? _tasks;
    private ITaskAssignmentRepository? _taskAssignments;
    private ITaskCommentRepository? _taskComments;
    private IDueDateUpdateRequestRepository? _dueDateRequests;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    // Lazy initialization of repositories
    public IUserRepository Users =>
        _users ??= new UserRepository(_context);

    public IProjectRepository Projects =>
        _projects ??= new ProjectRepository(_context);

    public ITaskRepository Tasks =>
        _tasks ??= new TaskRepository(_context);

    public ITaskAssignmentRepository TaskAssignments =>
        _taskAssignments ??= new TaskAssignmentRepository(_context);

    public ITaskCommentRepository TaskComments =>
        _taskComments ??= new TaskCommentRepository(_context);
    public IDueDateUpdateRequestRepository DueDateUpdateRequests =>
        _dueDateRequests ??= new DueDateUpdateRequestRepository(_context);
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _context.SaveChangesAsync(cancellationToken);

            if (_transaction != null)
            {
                await _transaction.CommitAsync(cancellationToken);
            }
        }
        catch
        {
            await RollbackTransactionAsync(cancellationToken);
            throw;
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}
