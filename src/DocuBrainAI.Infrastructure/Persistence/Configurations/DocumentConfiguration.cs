using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DocuBrainAI.Domain.Entities;

namespace DocuBrainAI.Infrastructure.Persistence.Configurations;

/// <summary>
/// Document entity configuration
/// </summary>
public class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.ToTable("Documents");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.FileName)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(d => d.FilePath)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(d => d.ContentType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(d => d.VectorId)
            .HasMaxLength(200);

        builder.Property(d => d.ProcessingError)
            .HasMaxLength(2000);

        // Index'ler - performans için kritik
        builder.HasIndex(d => d.WorkspaceId);
        builder.HasIndex(d => d.IsProcessed);
        builder.HasIndex(d => d.CreatedDate);
        builder.HasIndex(d => new { d.WorkspaceId, d.IsProcessed }); // Composite index

        // Full-text search için (PostgreSQL)
        // PostgreSQL tsvector kullanımı için
        // builder.HasIndex(d => d.FileName).HasMethod("gin");

        // İlişkiler
        builder.HasMany(d => d.ChatSessions)
            .WithOne(s => s.Document)
            .HasForeignKey(s => s.DocumentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
