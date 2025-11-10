using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManagement.Core.Entities;

namespace TaskManagement.Infrastructure.Data;

public class TaskCommentConfiguration : IEntityTypeConfiguration<TaskComment>
{
    public void Configure(EntityTypeBuilder<TaskComment> builder)
    {
        builder.ToTable("TaskComments");

        builder.HasKey(tc => tc.Id);

        builder.Property(tc => tc.TaskId)
            .IsRequired();

        builder.Property(tc => tc.UserId)
            .IsRequired();

        builder.Property(tc => tc.Comment)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(tc => tc.ParentCommentId)
            .IsRequired(false);

        builder.Property(tc => tc.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(tc => tc.UpdatedAt)
            .IsRequired(false);

        builder.Property(tc => tc.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(tc => tc.DeletedAt)
            .IsRequired(false);

        // Relationships
        builder.HasOne(tc => tc.Task)
            .WithMany(t => t.TaskComments)
            .HasForeignKey(tc => tc.TaskId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(tc => tc.User)
            .WithMany(u => u.TaskComments)
            .HasForeignKey(tc => tc.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Self-referencing relationship for replies
        builder.HasOne(tc => tc.ParentComment)
            .WithMany(tc => tc.Replies)
            .HasForeignKey(tc => tc.ParentCommentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(tc => tc.TaskId);
        builder.HasIndex(tc => tc.UserId);
        builder.HasIndex(tc => tc.ParentCommentId);
        builder.HasIndex(tc => tc.CreatedAt);

        // Ignore computed properties
        builder.Ignore(tc => tc.IsReply);
    }
}