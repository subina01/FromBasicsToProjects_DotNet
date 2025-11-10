using Microsoft.EntityFrameworkCore;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;

namespace TaskManagement.Infrastructure.Data;


/// <summary>
/// Database initializer for seeding initial data
/// </summary>
public static class DbInitializer
{
    public static async Task InitializeAsync(ApplicationDbContext context)
    {
        // Apply pending migrations
        await context.Database.MigrateAsync();

        // Check if database is already seeded
        if (await context.Users.AnyAsync())
        {
            return; // Database has been seeded
        }

        await SeedDataAsync(context);
    }

    private static async Task SeedDataAsync(ApplicationDbContext context)
    {
        // Seed Users
        var adminUser = new User
        {
            Email = "admin@taskmanagement.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin@123"),
            FirstName = "System",
            LastName = "Administrator",
            Role = UserRole.Admin,
            IsActive = true,
            PhoneNumber = "+1234567890"
        };

        var managerUser = new User
        {
            Email = "manager@taskmanagement.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Manager@123"),
            FirstName = "Project",
            LastName = "Manager",
            Role = UserRole.Manager,
            IsActive = true,
            PhoneNumber = "+1234567891"
        };

        var developerUser1 = new User
        {
            Email = "developer1@taskmanagement.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Developer@123"),
            FirstName = "John",
            LastName = "Doe",
            Role = UserRole.Developer,
            IsActive = true,
            PhoneNumber = "+1234567892"
        };

        var developerUser2 = new User
        {
            Email = "developer2@taskmanagement.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Developer@123"),
            FirstName = "Jane",
            LastName = "Smith",
            Role = UserRole.Developer,
            IsActive = true,
            PhoneNumber = "+1234567893"
        };

        await context.Users.AddRangeAsync(adminUser, managerUser, developerUser1, developerUser2);
        await context.SaveChangesAsync();

        // Seed Projects
        var project1 = new Project
        {
            Name = "E-Commerce Platform",
            Description = "Build a modern e-commerce platform with microservices architecture",
            StartDate = DateTime.UtcNow.AddDays(-30),
            EndDate = DateTime.UtcNow.AddDays(60),
            Status = ProjectStatus.Active,
            Budget = 150000,
            ClientName = "TechCorp Inc.",
            CreatedById = managerUser.Id
        };

        var project2 = new Project
        {
            Name = "Mobile App Development",
            Description = "Develop cross-platform mobile application for task management",
            StartDate = DateTime.UtcNow.AddDays(-15),
            EndDate = DateTime.UtcNow.AddDays(45),
            Status = ProjectStatus.Active,
            Budget = 80000,
            ClientName = "StartupXYZ",
            CreatedById = managerUser.Id
        };

        await context.Projects.AddRangeAsync(project1, project2);
        await context.SaveChangesAsync();

        // Seed Tasks
        var task1 = new TaskItem
        {
            Title = "Setup development environment",
            Description = "Configure development tools, IDE, and project structure",
            ProjectId = project1.Id,
            Status = Core.Enums.TaskStatus.Completed,
            Priority = TaskPriority.High,
            DueDate = DateTime.UtcNow.AddDays(-25),
            EstimatedHours = 8,
            ActualHours = 6,
            CreatedById = managerUser.Id,
            StartDate = DateTime.UtcNow.AddDays(-30),
            CompletedDate = DateTime.UtcNow.AddDays(-25),
            ProgressPercentage = 100
        };

        var task2 = new TaskItem
        {
            Title = "Implement user authentication",
            Description = "Develop JWT-based authentication system with role management",
            ProjectId = project1.Id,
            Status = Core.Enums.TaskStatus.InProgress,
            Priority = TaskPriority.High,
            DueDate = DateTime.UtcNow.AddDays(5),
            EstimatedHours = 20,
            ActualHours = 12,
            CreatedById = managerUser.Id,
            StartDate = DateTime.UtcNow.AddDays(-10),
            ProgressPercentage = 60
        };

        var task3 = new TaskItem
        {
            Title = "Design database schema",
            Description = "Create entity relationship diagram and database design",
            ProjectId = project1.Id,
            Status = Core.Enums.TaskStatus.Completed,
            Priority = TaskPriority.Critical,
            DueDate = DateTime.UtcNow.AddDays(-20),
            EstimatedHours = 12,
            ActualHours = 10,
            CreatedById = managerUser.Id,
            StartDate = DateTime.UtcNow.AddDays(-28),
            CompletedDate = DateTime.UtcNow.AddDays(-20),
            ProgressPercentage = 100
        };

        var task4 = new TaskItem
        {
            Title = "Develop REST API endpoints",
            Description = "Create RESTful API endpoints for all business operations",
            ProjectId = project1.Id,
            Status = Core.Enums.TaskStatus.New,
            Priority = TaskPriority.High,
            DueDate = DateTime.UtcNow.AddDays(15),
            EstimatedHours = 30,
            CreatedById = managerUser.Id
        };

        var task5 = new TaskItem
        {
            Title = "Mobile UI/UX design",
            Description = "Design user interface and user experience for mobile app",
            ProjectId = project2.Id,
            Status = Core.Enums.TaskStatus.InProgress,
            Priority = TaskPriority.Medium,
            DueDate = DateTime.UtcNow.AddDays(10),
            EstimatedHours = 25,
            ActualHours = 15,
            CreatedById = managerUser.Id,
            StartDate = DateTime.UtcNow.AddDays(-5),
            ProgressPercentage = 60
        };

        await context.Tasks.AddRangeAsync(task1, task2, task3, task4, task5);
        await context.SaveChangesAsync();

        // Seed Task Assignments
        var assignment1 = new TaskAssignment
        {
            TaskId = task2.Id,
            UserId = developerUser1.Id,
            AssignedById = managerUser.Id,
            AssignedDate = DateTime.UtcNow.AddDays(-10),
            Notes = "Focus on security best practices"
        };

        var assignment2 = new TaskAssignment
        {
            TaskId = task5.Id,
            UserId = developerUser2.Id,
            AssignedById = managerUser.Id,
            AssignedDate = DateTime.UtcNow.AddDays(-5),
            Notes = "Follow Material Design guidelines"
        };

        await context.TaskAssignments.AddRangeAsync(assignment1, assignment2);
        await context.SaveChangesAsync();

        // Seed Task Comments
        var comment1 = new TaskComment
        {
            TaskId = task2.Id,
            UserId = developerUser1.Id,
            Comment = "Started implementing JWT token generation. Need clarification on token expiry time."
        };

        var comment2 = new TaskComment
        {
            TaskId = task2.Id,
            UserId = managerUser.Id,
            Comment = "Set token expiry to 1 hour with refresh token support for 7 days."
        };

        var comment3 = new TaskComment
        {
            TaskId = task5.Id,
            UserId = developerUser2.Id,
            Comment = "Completed initial wireframes. Ready for review."
        };

        await context.TaskComments.AddRangeAsync(comment1, comment2, comment3);
        await context.SaveChangesAsync();
    }
}
