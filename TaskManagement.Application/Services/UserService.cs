using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Application.DTOs.Auth;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.User;
using TaskManagement.Application.Exceptions;
using TaskManagement.Application.Interfaces;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.Application.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UserService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<UserDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("User", id);

        return _mapper.Map<UserDto>(user);
    }

    public async Task<PaginatedResult<UserDto>> GetAllAsync(UserFilterParams filterParams, CancellationToken cancellationToken = default)
    {
        var predicate = BuildUserFilterPredicate(filterParams);

        var (users, totalCount) = await _unitOfWork.Users.GetPagedAsync(
            filterParams.PageNumber,
            filterParams.PageSize,
            predicate,
            u => u.CreatedAt,
            false,
            cancellationToken);

        return new PaginatedResult<UserDto>
        {
            Items = _mapper.Map<IEnumerable<UserDto>>(users),
            PageNumber = filterParams.PageNumber,
            PageSize = filterParams.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<UserDto> CreateAsync(CreateUserDto createDto, CancellationToken cancellationToken = default)
    {
        if (!await _unitOfWork.Users.IsEmailUniqueAsync(createDto.Email, cancellationToken: cancellationToken))
            throw new ConflictException("Email is already registered.");

        var user = _mapper.Map<User>(createDto);
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(createDto.Password);
        user.IsActive = true;

        await _unitOfWork.Users.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<UserDto>(user);
    }

    public async Task<UserDto> UpdateAsync(Guid id, UpdateUserDto updateDto, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("User", id);

        if (updateDto.FirstName != null) user.FirstName = updateDto.FirstName;
        if (updateDto.LastName != null) user.LastName = updateDto.LastName;
        if (updateDto.PhoneNumber != null) user.PhoneNumber = updateDto.PhoneNumber;
        if (updateDto.Role.HasValue) user.Role = updateDto.Role.Value;
        if (updateDto.IsActive.HasValue) user.IsActive = updateDto.IsActive.Value;

        user.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Users.UpdateAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<UserDto>(user);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("User", id);

        await _unitOfWork.Users.SoftDeleteAsync(id, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<UserProfileDto> GetProfileAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken)
            ?? throw new NotFoundException("User", userId);

        var activeAssignments = await _unitOfWork.TaskAssignments.GetActiveAssignmentsByUserAsync(userId, cancellationToken);
        var completedAssignments = await _unitOfWork.TaskAssignments.GetCompletedAssignmentsByUserAsync(userId, cancellationToken);
        var createdProjects = await _unitOfWork.Projects.GetProjectsByUserAsync(userId, cancellationToken);
        var createdTasks = await _unitOfWork.Tasks.FindAsync(t => t.CreatedById == userId, cancellationToken);

        var profile = _mapper.Map<UserProfileDto>(user);
        profile.TotalProjectsCreated = createdProjects.Count();
        profile.TotalTasksCreated = createdTasks.Count();
        profile.ActiveAssignments = activeAssignments.Count();
        profile.CompletedAssignments = completedAssignments.Count();

        return profile;
    }

    public async Task<IEnumerable<UserDto>> GetUsersByRoleAsync(UserRole role, CancellationToken cancellationToken = default)
    {
        var users = await _unitOfWork.Users.GetUsersByRoleAsync(role, cancellationToken);
        return _mapper.Map<IEnumerable<UserDto>>(users);
    }

    public async Task<IEnumerable<UserDto>> GetActiveUsersAsync(CancellationToken cancellationToken = default)
    {
        var users = await _unitOfWork.Users.GetActiveUsersAsync(cancellationToken);
        return _mapper.Map<IEnumerable<UserDto>>(users);
    }

    // ---------------- Filter Predicate ----------------
    private static Expression<Func<User, bool>> BuildUserFilterPredicate(UserFilterParams filterParams)
    {
        return u =>
            (!filterParams.Role.HasValue || u.Role == filterParams.Role.Value) &&
            (!filterParams.IsActive.HasValue || u.IsActive == filterParams.IsActive.Value) &&
            (string.IsNullOrWhiteSpace(filterParams.SearchTerm) ||
                u.FirstName.ToLower().Contains(filterParams.SearchTerm.ToLower()) ||
                u.LastName.ToLower().Contains(filterParams.SearchTerm.ToLower()) ||
                u.Email.ToLower().Contains(filterParams.SearchTerm.ToLower()));
    }
}