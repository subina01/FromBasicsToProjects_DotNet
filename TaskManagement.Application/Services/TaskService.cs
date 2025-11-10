using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.Task;
using TaskManagement.Application.Exceptions;
using TaskManagement.Application.Interfaces;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.Application.Services;

public class TaskService : ITaskService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public TaskService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<TaskDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var task = await _unitOfWork.Tasks.GetTaskWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException("Task", id);

        return _mapper.Map<TaskDto>(task);
    }

    public async Task<TaskDetailsDto> GetDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var task = await _unitOfWork.Tasks.GetTaskWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException("Task", id);

        return _mapper.Map<TaskDetailsDto>(task);
    }

    public async Task<PaginatedResult<TaskDto>> GetAllAsync(TaskFilterParams filterParams, CancellationToken cancellationToken = default)
    {
        var predicate = BuildTaskFilterPredicate(filterParams);

        var (tasks, totalCount) = await _unitOfWork.Tasks.GetPagedAsync(
            filterParams.PageNumber,
            filterParams.PageSize,
            predicate,
            t => t.CreatedAt,
            false,
            cancellationToken);

        return new PaginatedResult<TaskDto>
        {
            Items = _mapper.Map<IEnumerable<TaskDto>>(tasks),
            PageNumber = filterParams.PageNumber,
            PageSize = filterParams.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<TaskDto> CreateAsync(CreateTaskDto createDto, Guid userId, CancellationToken cancellationToken = default)
    {
        // Fetch project
        var project = await _unitOfWork.Projects
            .FirstOrDefaultAsync(p => p.Id == createDto.ProjectId, cancellationToken);

        if (project == null)
            throw new NotFoundException("Project", createDto.ProjectId);

        if (createDto.DueDate.HasValue && project.EndDate.HasValue && createDto.DueDate.Value > project.EndDate.Value)
        {
            throw new BusinessException(
                $"Task due date ({createDto.DueDate.Value:yyyy-MM-dd}) cannot exceed the project end date ({project.EndDate.Value:yyyy-MM-dd}).");
        }

        var task = _mapper.Map<TaskItem>(createDto);
        task.CreatedById = userId;
        task.StartDate = DateTime.UtcNow;

        task.CalculateEstimatedHours();

        await _unitOfWork.Tasks.AddAsync(task, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var createdTask = await _unitOfWork.Tasks
            .GetTaskWithDetailsAsync(task.Id, cancellationToken);

        return _mapper.Map<TaskDto>(createdTask);
    }

    public async Task<TaskDto> UpdateAsync(Guid id, UpdateTaskDto updateDto, CancellationToken cancellationToken = default)
    {
        var task = await _unitOfWork.Tasks.GetTaskWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException("Task", id);


        if (updateDto.Title != null) task.Title = updateDto.Title;
        if (updateDto.Description != null) task.Description = updateDto.Description;
        if (updateDto.Status.HasValue) task.Status = updateDto.Status.Value;
        if (updateDto.Priority.HasValue) task.Priority = updateDto.Priority.Value;

        if (updateDto.ActualHours.HasValue) task.ActualHours = updateDto.ActualHours;
        if (updateDto.ProgressPercentage.HasValue) task.ProgressPercentage = updateDto.ProgressPercentage;
        if (updateDto.Tags.HasValue) task.Tags = updateDto.Tags;

        if (updateDto.Status == Core.Enums.TaskStatus.Completed && !task.CompletedDate.HasValue)
            task.CompletedDate = DateTime.UtcNow;

        task.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Tasks.UpdateAsync(task, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var updatedTask = await _unitOfWork.Tasks.GetTaskWithDetailsAsync(task.Id, cancellationToken);
        return _mapper.Map<TaskDto>(updatedTask);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var task = await _unitOfWork.Tasks.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Task", id);

        await _unitOfWork.Tasks.SoftDeleteAsync(id, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<TaskDto> UpdateStatusAsync(Guid id, UpdateTaskStatusDto statusDto, CancellationToken cancellationToken = default)
    {
        var task = await _unitOfWork.Tasks.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Task", id);

        if (statusDto.Status.HasValue)
            task.Status = (Core.Enums.TaskStatus)statusDto.Status.Value;

        if (statusDto.ProgressPercentage.HasValue)
            task.ProgressPercentage = statusDto.ProgressPercentage;

        if (statusDto.ActualHours.HasValue)
            task.ActualHours = statusDto.ActualHours;

        if (task.Status == Core.Enums.TaskStatus.Completed)
            task.CompletedDate = DateTime.UtcNow;

        task.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Tasks.UpdateAsync(task, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<TaskDto>(task);
    }

    public async Task<IEnumerable<TaskDto>> GetTasksByProjectAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        var tasks = await _unitOfWork.Tasks.GetTasksByProjectAsync(projectId, cancellationToken);
        return _mapper.Map<IEnumerable<TaskDto>>(tasks);
    }

    public async Task<IEnumerable<TaskDto>> GetTasksByUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var tasks = await _unitOfWork.Tasks.GetTasksByUserAsync(userId, cancellationToken);
        return _mapper.Map<IEnumerable<TaskDto>>(tasks);
    }

    public async Task<IEnumerable<TaskDto>> GetOverdueTasksAsync(CancellationToken cancellationToken = default)
    {
        var tasks = await _unitOfWork.Tasks.GetOverdueTasksAsync(cancellationToken);
        return _mapper.Map<IEnumerable<TaskDto>>(tasks);
    }

    public async Task<IEnumerable<TaskDto>> GetUnassignedTasksAsync(Guid? projectId = null, CancellationToken cancellationToken = default)
    {
        var tasks = await _unitOfWork.Tasks.GetUnassignedTasksAsync(projectId, cancellationToken);
        return _mapper.Map<IEnumerable<TaskDto>>(tasks);
    }

    // -----------------------
    // FILTER PREDICATE 
    // -----------------------
    private static Expression<Func<TaskItem, bool>> BuildTaskFilterPredicate(TaskFilterParams filterParams)
    {
        return t =>
            (!filterParams.ProjectId.HasValue || t.ProjectId == filterParams.ProjectId.Value) &&
            (!filterParams.Status.HasValue || t.Status == filterParams.Status.Value) &&
            (!filterParams.Priority.HasValue || t.Priority == filterParams.Priority.Value) &&
            (!filterParams.IsOverdue.HasValue || !filterParams.IsOverdue.Value ||
                (t.DueDate.HasValue && t.DueDate.Value < DateTime.UtcNow && t.Status != Core.Enums.TaskStatus.Completed)) &&
            (string.IsNullOrWhiteSpace(filterParams.SearchTerm) ||
                t.Title.ToLower().Contains(filterParams.SearchTerm.ToLower()) ||
                (t.Description != null && t.Description.ToLower().Contains(filterParams.SearchTerm.ToLower())));
    }

    public async Task<TaskAssignmentDto> AssignTaskAsync(CreateTaskAssignmentDto assignmentDto, Guid assignedById, CancellationToken cancellationToken = default)
    {
        var taskExists = await _unitOfWork.Tasks.AnyAsync(t => t.Id == assignmentDto.TaskId, cancellationToken);
        if (!taskExists)
            throw new NotFoundException("Task", assignmentDto.TaskId);

        var userExists = await _unitOfWork.Users.AnyAsync(u => u.Id == assignmentDto.UserId, cancellationToken);
        if (!userExists)
            throw new NotFoundException("User", assignmentDto.UserId);

        var existingAssignment = await _unitOfWork.TaskAssignments
            .GetActiveAssignmentAsync(assignmentDto.TaskId, assignmentDto.UserId, cancellationToken);

        if (existingAssignment != null)
            throw new BusinessException("Task is already assigned to this user.");

        var assignment = new TaskAssignment
        {
            TaskId = assignmentDto.TaskId,
            UserId = assignmentDto.UserId,
            AssignedById = assignedById,
            Notes = assignmentDto.Notes,
            AssignedDate = DateTime.UtcNow
        };

        await _unitOfWork.TaskAssignments.AddAsync(assignment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var task = await _unitOfWork.Tasks.GetByIdAsync(assignmentDto.TaskId, cancellationToken);
        if (task!.Status == Core.Enums.TaskStatus.New)
        {
            task.Status = Core.Enums.TaskStatus.InProgress;
            await _unitOfWork.Tasks.UpdateAsync(task, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return _mapper.Map<TaskAssignmentDto>(assignment);
    }

    public async Task UnassignTaskAsync(Guid assignmentId, CancellationToken cancellationToken = default)
    {
        var assignment = await _unitOfWork.TaskAssignments.GetByIdAsync(assignmentId, cancellationToken)
            ?? throw new NotFoundException("TaskAssignment", assignmentId);

        await _unitOfWork.TaskAssignments.DeleteAsync(assignment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task CompleteAssignmentAsync(Guid assignmentId, CancellationToken cancellationToken = default)
    {
        var assignment = await _unitOfWork.TaskAssignments.GetByIdAsync(assignmentId, cancellationToken)
            ?? throw new NotFoundException("TaskAssignment", assignmentId);

        if (assignment.CompletedDate.HasValue)
            throw new BusinessException("Assignment is already completed.");

        assignment.CompletedDate = DateTime.UtcNow;

        await _unitOfWork.TaskAssignments.UpdateAsync(assignment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<TaskCommentDto> AddCommentAsync(CreateTaskCommentDto commentDto, Guid userId, CancellationToken cancellationToken = default)
    {
        var taskExists = await _unitOfWork.Tasks.AnyAsync(t => t.Id == commentDto.TaskId, cancellationToken);
        if (!taskExists)
            throw new NotFoundException("Task", commentDto.TaskId);

        if (commentDto.ParentCommentId.HasValue)
        {
            var parentExists = await _unitOfWork.TaskComments.AnyAsync(c => c.Id == commentDto.ParentCommentId.Value, cancellationToken);
            if (!parentExists)
                throw new NotFoundException("ParentComment", commentDto.ParentCommentId.Value);
        }

        var comment = new TaskComment
        {
            TaskId = commentDto.TaskId,
            UserId = userId,
            Comment = commentDto.Comment,
            ParentCommentId = commentDto.ParentCommentId
        };

        await _unitOfWork.TaskComments.AddAsync(comment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<TaskCommentDto>(comment);
    }

    public async Task<IEnumerable<TaskCommentDto>> GetTaskCommentsAsync(Guid taskId, CancellationToken cancellationToken = default)
    {
        var comments = await _unitOfWork.TaskComments.GetCommentsByTaskAsync(taskId, cancellationToken);
        return _mapper.Map<IEnumerable<TaskCommentDto>>(comments);
    }

    // -----------------------
    // ADDED: DUE DATE UPDATE REQUEST METHODS
    // -----------------------
    public async Task<DueDateUpdateRequestDto> RequestDueDateUpdateAsync(CreateDueDateUpdateRequestDto requestDto, Guid userId, CancellationToken cancellationToken = default)
    {
        var task = await _unitOfWork.Tasks.GetByIdAsync(requestDto.TaskId, cancellationToken)
            ?? throw new NotFoundException("Task", requestDto.TaskId);

        if (!task.DueDate.HasValue)
            throw new BusinessException("Task does not have a due date to update.");

        if (requestDto.RequestedDueDate <= DateTime.UtcNow)
            throw new BusinessException("Requested due date must be in the future.");

        var pendingRequests = await _unitOfWork.DueDateUpdateRequests
            .GetRequestsByTaskAsync(requestDto.TaskId, cancellationToken);

        if (pendingRequests.Any(r => r.Status == DueDateRequestStatus.Pending))
            throw new BusinessException("There is already a pending due date update request for this task.");

        var request = new DueDateUpdateRequest
        {
            TaskId = requestDto.TaskId,
            RequestedById = userId,
            CurrentDueDate = task.DueDate.Value,
            RequestedDueDate = requestDto.RequestedDueDate,
            Reason = requestDto.Reason,
            Status = DueDateRequestStatus.Pending
        };

        await _unitOfWork.DueDateUpdateRequests.AddAsync(request, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var createdRequest = await _unitOfWork.DueDateUpdateRequests
            .GetRequestWithDetailsAsync(request.Id, cancellationToken);

        return _mapper.Map<DueDateUpdateRequestDto>(createdRequest);
    }

    public async Task<DueDateUpdateRequestDto> ReviewDueDateRequestAsync(Guid requestId, ReviewDueDateRequestDto reviewDto, Guid adminId, CancellationToken cancellationToken = default)
    {
        var request = await _unitOfWork.DueDateUpdateRequests.GetRequestWithDetailsAsync(requestId, cancellationToken)
            ?? throw new NotFoundException("DueDateUpdateRequest", requestId);

        if (request.Status != DueDateRequestStatus.Pending)
            throw new BusinessException("This request has already been reviewed.");

        var task = await _unitOfWork.Tasks.GetTaskWithDetailsAsync(request.TaskId, cancellationToken)
            ?? throw new NotFoundException("Task", request.TaskId);

        // ADDED: Validate against project end date if approving
        if (reviewDto.Approved)
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(task.ProjectId, cancellationToken);
            if (project != null && project.EndDate.HasValue && request.RequestedDueDate > project.EndDate.Value)
            {
                throw new BusinessException(
                    $"Cannot approve due date request. The requested due date ({request.RequestedDueDate:yyyy-MM-dd}) " +
                    $"exceeds the project end date ({project.EndDate.Value:yyyy-MM-dd}).");
            }
        }

        request.Status = reviewDto.Approved ? DueDateRequestStatus.Approved : DueDateRequestStatus.Rejected;
        request.ReviewedById = adminId;
        request.ReviewedAt = DateTime.UtcNow;
        request.ReviewNotes = reviewDto.ReviewNotes;
        request.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.DueDateUpdateRequests.UpdateAsync(request, cancellationToken);

        // If approved, update the task's due date and recalculate estimated hours
        if (reviewDto.Approved)
        {
            task.DueDate = request.RequestedDueDate;
            task.CalculateEstimatedHours();
            task.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Tasks.UpdateAsync(task, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var updatedRequest = await _unitOfWork.DueDateUpdateRequests
            .GetRequestWithDetailsAsync(requestId, cancellationToken);

        return _mapper.Map<DueDateUpdateRequestDto>(updatedRequest);
    }

    public async Task<IEnumerable<DueDateUpdateRequestDto>> GetPendingDueDateRequestsAsync(CancellationToken cancellationToken = default)
    {
        var requests = await _unitOfWork.DueDateUpdateRequests.GetPendingRequestsAsync(cancellationToken);
        return _mapper.Map<IEnumerable<DueDateUpdateRequestDto>>(requests);
    }

    public async Task<IEnumerable<DueDateUpdateRequestDto>> GetDueDateRequestsByTaskAsync(Guid taskId, CancellationToken cancellationToken = default)
    {
        var requests = await _unitOfWork.DueDateUpdateRequests.GetRequestsByTaskAsync(taskId, cancellationToken);
        return _mapper.Map<IEnumerable<DueDateUpdateRequestDto>>(requests);
    }
}
