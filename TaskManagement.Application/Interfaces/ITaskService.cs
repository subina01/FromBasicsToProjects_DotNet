using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.Task;

namespace TaskManagement.Application.Interfaces;


/// <summary>
/// Task service interface
/// </summary>
public interface ITaskService
{
    Task<TaskDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TaskDetailsDto> GetDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PaginatedResult<TaskDto>> GetAllAsync(TaskFilterParams filterParams, CancellationToken cancellationToken = default);
    Task<TaskDto> CreateAsync(CreateTaskDto createDto, Guid userId, CancellationToken cancellationToken = default);
    Task<TaskDto> UpdateAsync(Guid id, UpdateTaskDto updateDto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TaskDto> UpdateStatusAsync(Guid id, UpdateTaskStatusDto statusDto, CancellationToken cancellationToken = default);
    Task<IEnumerable<TaskDto>> GetTasksByProjectAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<IEnumerable<TaskDto>> GetTasksByUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<TaskDto>> GetOverdueTasksAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<TaskDto>> GetUnassignedTasksAsync(Guid? projectId = null, CancellationToken cancellationToken = default);
    Task<TaskAssignmentDto> AssignTaskAsync(CreateTaskAssignmentDto assignmentDto, Guid assignedById, CancellationToken cancellationToken = default);
    Task UnassignTaskAsync(Guid assignmentId, CancellationToken cancellationToken = default);
    Task CompleteAssignmentAsync(Guid assignmentId, CancellationToken cancellationToken = default);
    Task<TaskCommentDto> AddCommentAsync(CreateTaskCommentDto commentDto, Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<TaskCommentDto>> GetTaskCommentsAsync(Guid taskId, CancellationToken cancellationToken = default);
    Task<DueDateUpdateRequestDto> RequestDueDateUpdateAsync(CreateDueDateUpdateRequestDto requestDto, Guid userId, CancellationToken cancellationToken = default);
    Task<DueDateUpdateRequestDto> ReviewDueDateRequestAsync(Guid requestId, ReviewDueDateRequestDto reviewDto, Guid adminId, CancellationToken cancellationToken = default);
    Task<IEnumerable<DueDateUpdateRequestDto>> GetPendingDueDateRequestsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<DueDateUpdateRequestDto>> GetDueDateRequestsByTaskAsync(Guid taskId, CancellationToken cancellationToken = default);
}
