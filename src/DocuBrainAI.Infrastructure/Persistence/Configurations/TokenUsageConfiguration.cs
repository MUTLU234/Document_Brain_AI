using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DocuBrainAI.Domain.Entities;

namespace DocuBrainAI.Infrastructure.Persistence.Configurations;

/// <summary>
/// TokenUsage entity configuration
/// </summary>
public class TokenUsageConfiguration : IEntityTypeConfiguration<TokenUsage>
{
    public void Configure(EntityTypeBuilder<TokenUsage> builder)
    {
        builder.ToTable("TokenUsages");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.UserId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(t => t.Cost)
            .HasPrecision(18, 6); // Decimal hassasiyet

        builder.Property(t => t.Model)
            .HasMaxLength(100);

        // Index'ler - maliyet raporlama için kritik
        builder.HasIndex(t => t.UserId);
        builder.HasIndex(t => t.WorkspaceId);
        builder.HasIndex(t => t.SessionId);
        builder.HasIndex(t => t.OperationType);
        builder.HasIndex(t => t.Timestamp);
        builder.HasIndex(t => new { t.UserId, t.Timestamp }); // Composite - kullanıcı bazlı raporlar
        builder.HasIndex(t => new { t.WorkspaceId, t.Timestamp }); // Composite - workspace bazlı raporlar

        // OperationType enum conversion
        builder.Property(t => t.OperationType)
            .HasConversion<string>();
    }
}
