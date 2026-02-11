using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DocuBrainAI.Domain.Entities;

namespace DocuBrainAI.Infrastructure.Persistence.Configurations;

/// <summary>
/// AuditLog entity configuration
/// </summary>
public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("AuditLogs");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.UserId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.Action)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(a => a.ResourceType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.ResourceId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.IpAddress)
            .HasMaxLength(50);

        builder.Property(a => a.UserAgent)
            .HasMaxLength(500);

        builder.Property(a => a.AdditionalData)
            .HasColumnType("jsonb"); // PostgreSQL JSON tipi

        builder.Property(a => a.ErrorMessage)
            .HasMaxLength(2000);

        // Index'ler - audit sorgulama performansı için
        builder.HasIndex(a => a.UserId);
        builder.HasIndex(a => a.Action);
        builder.HasIndex(a => a.ResourceType);
        builder.HasIndex(a => a.Timestamp);
        builder.HasIndex(a => new { a.UserId, a.Timestamp }); // Composite
        builder.HasIndex(a => new { a.ResourceType, a.ResourceId }); // Composite
    }
}
