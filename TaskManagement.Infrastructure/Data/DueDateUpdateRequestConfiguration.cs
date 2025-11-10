using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Core.Entities;

namespace TaskManagement.Infrastructure.Data;

public class DueDateUpdateRequestConfiguration : IEntityTypeConfiguration<DueDateUpdateRequest>
{
    public void Configure(EntityTypeBuilder<DueDateUpdateRequest> builder)
    {
        builder.ToTable("DueDateUpdateRequests");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.TaskId)
            .IsRequired();

        builder.Property(r => r.RequestedById)
            .IsRequired();

        builder.Property(r => r.CurrentDueDate)
            .IsRequired();

        builder.Property(r => r.RequestedDueDate)
            .IsRequired();

        builder.Property(r => r.Reason)
            .HasMaxLength(1000);

        builder.Property(r => r.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(r => r.ReviewedById)
            .IsRequired(false);

        builder.Property(r => r.ReviewedAt)
            .IsRequired(false);

        builder.Property(r => r.ReviewNotes)
            .HasMaxLength(1000);

        builder.Property(r => r.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(r => r.UpdatedAt)
            .IsRequired(false);

        builder.Property(r => r.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(r => r.DeletedAt)
            .IsRequired(false);

        // Relationships
        builder.HasOne(r => r.Task)
            .WithMany()
            .HasForeignKey(r => r.TaskId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(r => r.RequestedBy)
            .WithMany()
            .HasForeignKey(r => r.RequestedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.ReviewedBy)
            .WithMany()
            .HasForeignKey(r => r.ReviewedById)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(r => r.TaskId);
        builder.HasIndex(r => r.RequestedById);
        builder.HasIndex(r => r.Status);
        builder.HasIndex(r => new { r.TaskId, r.Status });
    }
}
