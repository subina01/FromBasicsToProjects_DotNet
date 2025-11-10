using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.Project;
using TaskManagement.Application.Exceptions;
using TaskManagement.Application.Interfaces;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.Application.Services;

public class ProjectService : IProjectService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ProjectService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ProjectDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var project = await _unitOfWork.Projects.GetProjectWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException("Project", id);

        return _mapper.Map<ProjectDto>(project);
    }

    public async Task<ProjectDetailsDto> GetDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var project = await _unitOfWork.Projects.GetProjectWithTasksAsync(id, cancellationToken)
            ?? throw new NotFoundException("Project", id);

        var projectDetails = _mapper.Map<ProjectDetailsDto>(project);

        projectDetails.NewTasks = project.Tasks.Count(t => t.Status == Core.Enums.TaskStatus.New);
        projectDetails.InProgressTasks = project.Tasks.Count(t => t.Status == Core.Enums.TaskStatus.InProgress);
        projectDetails.RecentTasks = _mapper.Map<List<TaskSummaryDto>>(
            project.Tasks.OrderByDescending(t => t.CreatedAt).Take(10));

        return projectDetails;
    }

    public async Task<PaginatedResult<ProjectDto>> GetAllAsync(ProjectFilterParams filterParams, CancellationToken cancellationToken = default)
    {
        var predicate = BuildProjectFilterPredicate(filterParams);

        var (projects, totalCount) = await _unitOfWork.Projects.GetPagedAsync(
            filterParams.PageNumber,
            filterParams.PageSize,
            predicate,
            p => p.CreatedAt,
            false,
            cancellationToken);

        return new PaginatedResult<ProjectDto>
        {
            Items = _mapper.Map<IEnumerable<ProjectDto>>(projects),
            PageNumber = filterParams.PageNumber,
            PageSize = filterParams.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<ProjectDto> CreateAsync(CreateProjectDto createDto, Guid userId, CancellationToken cancellationToken = default)
    {
        if (!await _unitOfWork.Projects.IsProjectNameUniqueAsync(createDto.Name, cancellationToken: cancellationToken))
            throw new ConflictException("Project name already exists.");

        var project = _mapper.Map<Project>(createDto);
        project.CreatedById = userId;

        await _unitOfWork.Projects.AddAsync(project, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ProjectDto>(await _unitOfWork.Projects.GetProjectWithDetailsAsync(project.Id, cancellationToken));
    }

    public async Task<ProjectDto> UpdateAsync(Guid id, UpdateProjectDto updateDto, CancellationToken cancellationToken = default)
    {
        var project = await _unitOfWork.Projects.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Project", id);

        if (updateDto.Name != null && updateDto.Name != project.Name)
        {
            if (!await _unitOfWork.Projects.IsProjectNameUniqueAsync(updateDto.Name, id, cancellationToken))
                throw new ConflictException("Project name already exists.");
            project.Name = updateDto.Name;
        }

        if (updateDto.Description != null) project.Description = updateDto.Description;
        if (updateDto.StartDate.HasValue) project.StartDate = updateDto.StartDate.Value;
        if (updateDto.Status.HasValue) project.Status = updateDto.Status.Value;
        if (updateDto.Budget.HasValue) project.Budget = updateDto.Budget;
        if (updateDto.ClientName != null) project.ClientName = updateDto.ClientName;

        project.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Projects.UpdateAsync(project, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ProjectDto>(await _unitOfWork.Projects.GetProjectWithDetailsAsync(id, cancellationToken));
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var project = await _unitOfWork.Projects.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Project", id);

        var hasTasks = await _unitOfWork.Tasks.AnyAsync(t => t.ProjectId == id, cancellationToken);
        if (hasTasks)
            throw new BusinessException("Cannot delete project with existing tasks.");

        await _unitOfWork.Projects.SoftDeleteAsync(id, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IEnumerable<ProjectDto>> GetProjectsByStatusAsync(ProjectStatus status, CancellationToken cancellationToken = default)
    {
        var projects = await _unitOfWork.Projects.GetProjectsByStatusAsync(status, cancellationToken);
        return _mapper.Map<IEnumerable<ProjectDto>>(projects);
    }

    public async Task<IEnumerable<ProjectDto>> GetUserProjectsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var projects = await _unitOfWork.Projects.GetProjectsByUserAsync(userId, cancellationToken);
        return _mapper.Map<IEnumerable<ProjectDto>>(projects);
    }

    public async Task<IEnumerable<ProjectDto>> GetOverdueProjectsAsync(CancellationToken cancellationToken = default)
    {
        var projects = await _unitOfWork.Projects.GetOverdueProjectsAsync(cancellationToken);
        return _mapper.Map<IEnumerable<ProjectDto>>(projects);
    }
    // ADDED: end date update with validation
    public async Task<ProjectDto> UpdateProjectEndDateAsync(Guid id, UpdateProjectEndDateDto updateDto, CancellationToken cancellationToken = default)
    {
        var project = await _unitOfWork.Projects.GetProjectWithTasksAsync(id, cancellationToken)
            ?? throw new NotFoundException("Project", id);

        if (updateDto.EndDate <= project.StartDate)
            throw new BusinessException("Project end date must be after the start date.");

        if (updateDto.EndDate < DateTime.UtcNow)
            throw new BusinessException("Project end date cannot be in the past.");

        // Validate that no tasks have due dates exceeding the new project end date
        var tasksExceedingEndDate = project.Tasks
            .Where(t => t.DueDate.HasValue && t.DueDate.Value > updateDto.EndDate)
            .ToList();

        if (tasksExceedingEndDate.Any())
        {
            var taskTitles = string.Join(", ", tasksExceedingEndDate.Select(t => $"'{t.Title}'"));
            throw new BusinessException(
                $"Cannot update project end date. The following tasks have due dates beyond the new end date: {taskTitles}. " +
                $"Please update task due dates first.");
        }

        project.EndDate = updateDto.EndDate;
        project.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Projects.UpdateAsync(project, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var updatedProject = await _unitOfWork.Projects.GetProjectWithDetailsAsync(id, cancellationToken);
        return _mapper.Map<ProjectDto>(updatedProject);
    }

    // -----------------------
    // FILTER PREDICATE
    // -----------------------
    private static Expression<Func<Project, bool>> BuildProjectFilterPredicate(ProjectFilterParams filterParams)
    {
        return p =>
            (!filterParams.Status.HasValue || p.Status == filterParams.Status.Value) &&
            (!filterParams.CreatedById.HasValue || p.CreatedById == filterParams.CreatedById.Value) &&
            (!filterParams.IsOverdue.HasValue || !filterParams.IsOverdue.Value ||
                (p.EndDate.HasValue && p.EndDate.Value < DateTime.UtcNow && p.Status != ProjectStatus.Completed)) &&
            (string.IsNullOrWhiteSpace(filterParams.SearchTerm) ||
                p.Name.ToLower().Contains(filterParams.SearchTerm.ToLower()) ||
                (p.Description != null && p.Description.ToLower().Contains(filterParams.SearchTerm.ToLower())));
    }
}
