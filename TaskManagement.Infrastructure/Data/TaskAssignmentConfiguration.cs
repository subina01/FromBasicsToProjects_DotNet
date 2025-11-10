using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManagement.Core.Entities;

namespace TaskManagement.Infrastructure.Data;

public class TaskAssignmentConfiguration : IEntityTypeConfiguration<TaskAssignment>
{
    public void Configure(EntityTypeBuilder<TaskAssignment> builder)
    {
        builder.ToTable("TaskAssignments");

        builder.HasKey(ta => ta.Id);

        builder.Property(ta => ta.TaskId)
            .IsRequired();

        builder.Property(ta => ta.UserId)
            .IsRequired();

        builder.Property(ta => ta.AssignedDate)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(ta => ta.CompletedDate)
            .IsRequired(false);

        builder.Property(ta => ta.Notes)
            .HasMaxLength(1000);

        builder.Property(ta => ta.AssignedById)
            .IsRequired();

        builder.Property(ta => ta.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(ta => ta.UpdatedAt)
            .IsRequired(false);

        builder.Property(ta => ta.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(ta => ta.DeletedAt)
            .IsRequired(false);

        // Relationships
        builder.HasOne(ta => ta.Task)
            .WithMany(t => t.TaskAssignments)
            .HasForeignKey(ta => ta.TaskId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ta => ta.User)
            .WithMany(u => u.TaskAssignments)
            .HasForeignKey(ta => ta.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ta => ta.AssignedBy)
            .WithMany()
            .HasForeignKey(ta => ta.AssignedById)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(ta => ta.TaskId);
        builder.HasIndex(ta => ta.UserId);
        builder.HasIndex(ta => new { ta.TaskId, ta.UserId });
        builder.HasIndex(ta => ta.AssignedDate);

        // Ignore computed properties
        builder.Ignore(ta => ta.IsCompleted);
        builder.Ignore(ta => ta.DaysToComplete);
    }
}