using AutoMapper;
using TaskManagement.Application.DTOs.Auth;
using TaskManagement.Application.DTOs.Project;
using TaskManagement.Application.DTOs.Report;
using TaskManagement.Application.DTOs.Task;
using TaskManagement.Application.DTOs.User;
using TaskManagement.Core.Entities;

namespace TaskManagement.Application.Mappings;


public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        // User mappings
        CreateMap<User, UserDto>()
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName));
        CreateMap<CreateUserDto, User>()
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedAt, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.Ignore())
            .ForMember(dest => dest.LastLoginAt, opt => opt.Ignore())
            .ForMember(dest => dest.RefreshToken, opt => opt.Ignore())
            .ForMember(dest => dest.RefreshTokenExpiryTime, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedProjects, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedTasks, opt => opt.Ignore())
            .ForMember(dest => dest.TaskAssignments, opt => opt.Ignore())
            .ForMember(dest => dest.TaskComments, opt => opt.Ignore());
        CreateMap<User, UserProfileDto>()
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
            .ForMember(dest => dest.TotalProjectsCreated, opt => opt.Ignore())
            .ForMember(dest => dest.TotalTasksCreated, opt => opt.Ignore())
            .ForMember(dest => dest.ActiveAssignments, opt => opt.Ignore())
            .ForMember(dest => dest.CompletedAssignments, opt => opt.Ignore());

        // Auth mappings
        CreateMap<RegisterRequestDto, User>()
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedAt, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.Ignore())
            .ForMember(dest => dest.LastLoginAt, opt => opt.Ignore())
            .ForMember(dest => dest.RefreshToken, opt => opt.Ignore())
            .ForMember(dest => dest.RefreshTokenExpiryTime, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedProjects, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedTasks, opt => opt.Ignore())
            .ForMember(dest => dest.TaskAssignments, opt => opt.Ignore())
            .ForMember(dest => dest.TaskComments, opt => opt.Ignore());
        CreateMap<User, RegisterResponseDto>()
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName));

        // Project mappings
        CreateMap<Project, ProjectDto>()
            .ForMember(dest => dest.CreatedByName, opt => opt.MapFrom(src => src.CreatedBy.FullName))
            .ForMember(dest => dest.TotalTasks, opt => opt.MapFrom(src => src.TotalTasks))
            .ForMember(dest => dest.CompletedTasks, opt => opt.MapFrom(src => src.CompletedTasks))
            .ForMember(dest => dest.CompletionPercentage, opt => opt.MapFrom(src => src.CompletionPercentage))
            .ForMember(dest => dest.IsOverdue, opt => opt.MapFrom(src => src.IsOverdue));
        CreateMap<CreateProjectDto, Project>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Tasks, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedAt, opt => opt.Ignore());
        CreateMap<Project, ProjectDetailsDto>()
            .ForMember(dest => dest.CreatedByName, opt => opt.MapFrom(src => src.CreatedBy.FullName))
            .ForMember(dest => dest.TotalTasks, opt => opt.MapFrom(src => src.TotalTasks))
            .ForMember(dest => dest.CompletedTasks, opt => opt.MapFrom(src => src.CompletedTasks))
            .ForMember(dest => dest.CompletionPercentage, opt => opt.MapFrom(src => src.CompletionPercentage))
            .ForMember(dest => dest.IsOverdue, opt => opt.MapFrom(src => src.IsOverdue))
            .ForMember(dest => dest.InProgressTasks, opt => opt.Ignore())
            .ForMember(dest => dest.NewTasks, opt => opt.Ignore())
            .ForMember(dest => dest.RecentTasks, opt => opt.Ignore());
        CreateMap<Project, ProjectProgressDto>()
            .ForMember(dest => dest.ProjectId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.ProjectName, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.TotalTasks, opt => opt.MapFrom(src => src.TotalTasks))
            .ForMember(dest => dest.CompletedTasks, opt => opt.MapFrom(src => src.CompletedTasks))
            .ForMember(dest => dest.CompletionPercentage, opt => opt.MapFrom(src => src.CompletionPercentage))
            .ForMember(dest => dest.IsOverdue, opt => opt.MapFrom(src => src.IsOverdue))
            .ForMember(dest => dest.InProgressTasks, opt => opt.Ignore())
            .ForMember(dest => dest.OverdueTasks, opt => opt.Ignore())
            .ForMember(dest => dest.TotalEstimatedHours, opt => opt.Ignore())
            .ForMember(dest => dest.TotalActualHours, opt => opt.Ignore())
            .ForMember(dest => dest.IsOnTrack, opt => opt.Ignore())
            .ForMember(dest => dest.DaysRemaining, opt => opt.Ignore());

        // Task mappings
        CreateMap<TaskItem, TaskDto>()
            .ForMember(dest => dest.IsOverdue, opt => opt.MapFrom(src => src.IsOverdue))
            .ForMember(dest => dest.IsAssigned, opt => opt.MapFrom(src => src.IsAssigned))
            .ForMember(dest => dest.DaysRemaining, opt => opt.MapFrom(src => src.DaysRemaining));
        CreateMap<CreateTaskDto, TaskItem>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
            .ForMember(dest => dest.Project, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.TaskAssignments, opt => opt.Ignore())
            .ForMember(dest => dest.TaskComments, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedAt, opt => opt.Ignore())
            .ForMember(dest => dest.StartDate, opt => opt.Ignore())
            .ForMember(dest => dest.CompletedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ProgressPercentage, opt => opt.Ignore())
            .ForMember(dest => dest.EstimatedHours, opt => opt.Ignore());
        CreateMap<TaskItem, TaskDetailsDto>()
            .ForMember(dest => dest.ProjectName, opt => opt.MapFrom(src => src.Project.Name))
            .ForMember(dest => dest.CreatedByName, opt => opt.MapFrom(src => src.CreatedBy.FullName))
            .ForMember(dest => dest.IsOverdue, opt => opt.MapFrom(src => src.IsOverdue))
            .ForMember(dest => dest.DaysRemaining, opt => opt.MapFrom(src => src.DaysRemaining))
            .ForMember(dest => dest.Assignments, opt => opt.MapFrom(src => src.TaskAssignments))
            .ForMember(dest => dest.Comments, opt => opt.MapFrom(src => src.TaskComments));
        CreateMap<TaskItem, TaskSummaryDto>();

        // Task Assignment mappings
        CreateMap<TaskAssignment, TaskAssignmentDto>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.FullName))
            .ForMember(dest => dest.AssignedByName, opt => opt.MapFrom(src => src.AssignedBy.FullName))
            .ForMember(dest => dest.IsCompleted, opt => opt.MapFrom(src => src.IsCompleted));

        // Task Comment mappings
        CreateMap<TaskComment, TaskCommentDto>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.FullName))
            .ForMember(dest => dest.Replies, opt => opt.MapFrom(src => src.Replies));

        // ADDED: Due Date Update Request mappings
        CreateMap<DueDateUpdateRequest, DueDateUpdateRequestDto>()
            .ForMember(dest => dest.TaskTitle, opt => opt.MapFrom(src => src.Task.Title))
            .ForMember(dest => dest.RequestedByName, opt => opt.MapFrom(src => src.RequestedBy.FullName))
            .ForMember(dest => dest.ReviewedByName, opt => opt.MapFrom(src => src.ReviewedBy != null ? src.ReviewedBy.FullName : null));
    }
}