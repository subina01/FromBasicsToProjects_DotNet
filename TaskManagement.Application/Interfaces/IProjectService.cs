using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.Project;
using TaskManagement.Core.Enums;

namespace TaskManagement.Application.Interfaces;

/// <summary>
/// Project service interface
/// </summary>
public interface IProjectService
{
    Task<ProjectDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ProjectDetailsDto> GetDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PaginatedResult<ProjectDto>> GetAllAsync(ProjectFilterParams filterParams, CancellationToken cancellationToken = default);
    Task<ProjectDto> CreateAsync(CreateProjectDto createDto, Guid userId, CancellationToken cancellationToken = default);
    Task<ProjectDto> UpdateAsync(Guid id, UpdateProjectDto updateDto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<ProjectDto>> GetProjectsByStatusAsync(ProjectStatus status, CancellationToken cancellationToken = default);
    Task<IEnumerable<ProjectDto>> GetUserProjectsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<ProjectDto>> GetOverdueProjectsAsync(CancellationToken cancellationToken = default);
    Task<ProjectDto> UpdateProjectEndDateAsync(Guid id, UpdateProjectEndDateDto updateDto, CancellationToken cancellationToken = default);
}