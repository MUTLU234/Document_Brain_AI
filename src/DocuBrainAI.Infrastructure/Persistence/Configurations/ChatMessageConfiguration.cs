using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DocuBrainAI.Domain.Entities;

namespace DocuBrainAI.Infrastructure.Persistence.Configurations;

/// <summary>
/// ChatMessage entity configuration
/// </summary>
public class ChatMessageConfiguration : IEntityTypeConfiguration<ChatMessage>
{
    public void Configure(EntityTypeBuilder<ChatMessage> builder)
    {
        builder.ToTable("ChatMessages");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Content)
            .IsRequired();

        builder.Property(m => m.RetrievedChunks)
            .HasColumnType("jsonb"); // PostgreSQL JSON tipi

        // Index'ler
        builder.HasIndex(m => m.SessionId);
        builder.HasIndex(m => m.Timestamp);

        // Role için conversion
        builder.Property(m => m.Role)
            .HasConversion<string>();
    }
}
