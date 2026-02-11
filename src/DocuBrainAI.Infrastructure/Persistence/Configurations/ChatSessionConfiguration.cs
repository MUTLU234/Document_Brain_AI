using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DocuBrainAI.Domain.Entities;

namespace DocuBrainAI.Infrastructure.Persistence.Configurations;

/// <summary>
/// ChatSession entity configuration
/// </summary>
public class ChatSessionConfiguration : IEntityTypeConfiguration<ChatSession>
{
    public void Configure(EntityTypeBuilder<ChatSession> builder)
    {
        builder.ToTable("ChatSessions");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.UserId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.Title)
            .HasMaxLength(500);

        // Index'ler
        builder.HasIndex(s => s.DocumentId);
        builder.HasIndex(s => s.UserId);
        builder.HasIndex(s => s.CreatedDate);

        // İlişkiler
        builder.HasMany(s => s.Messages)
            .WithOne(m => m.Session)
            .HasForeignKey(m => m.SessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(s => s.TokenUsages)
            .WithOne(t => t.Session)
            .HasForeignKey(t => t.SessionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
