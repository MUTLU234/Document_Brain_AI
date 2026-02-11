using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DocuBrainAI.Domain.Entities;

namespace DocuBrainAI.Infrastructure.Persistence.Configurations;

/// <summary>
/// Workspace entity configuration
/// </summary>
public class WorkspaceConfiguration : IEntityTypeConfiguration<Workspace>
{
    public void Configure(EntityTypeBuilder<Workspace> builder)
    {
        builder.ToTable("Workspaces");

        builder.HasKey(w => w.Id);

        builder.Property(w => w.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(w => w.Description)
            .HasMaxLength(1000);

        builder.Property(w => w.OwnerId)
            .IsRequired()
            .HasMaxLength(100);

        // Index'ler
        builder.HasIndex(w => w.OwnerId);
        builder.HasIndex(w => w.CreatedDate);

        // İlişkiler
        builder.HasMany(w => w.Documents)
            .WithOne(d => d.Workspace)
            .HasForeignKey(d => d.WorkspaceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(w => w.TokenUsages)
            .WithOne(t => t.Workspace)
            .HasForeignKey(t => t.WorkspaceId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
