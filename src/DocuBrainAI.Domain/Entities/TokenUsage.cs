using DocuBrainAI.Domain.Common;
using DocuBrainAI.Domain.Enums;

namespace DocuBrainAI.Domain.Entities;

/// <summary>
/// TokenUsage - Token kullanımı ve maliyet takibi (SaaS için kritik)
/// </summary>
public class TokenUsage : BaseEntity
{
    /// <summary>
    /// Kullanıcı ID
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Workspace ID (opsiyonel)
    /// </summary>
    public Guid? WorkspaceId { get; set; }

    /// <summary>
    /// Chat session ID (opsiyonel)
    /// </summary>
    public Guid? SessionId { get; set; }

    /// <summary>
    /// İşlem tipi (Embedding, Completion, vb.)
    /// </summary>
    public OperationType OperationType { get; set; }

    /// <summary>
    /// Kullanılan token sayısı
    /// </summary>
    public int TokenCount { get; set; }

    /// <summary>
    /// Prompt token sayısı (LLM için)
    /// </summary>
    public int? PromptTokens { get; set; }

    /// <summary>
    /// Completion token sayısı (LLM için)
    /// </summary>
    public int? CompletionTokens { get; set; }

    /// <summary>
    /// Maliyet (USD cinsinden)
    /// </summary>
    public decimal Cost { get; set; }

    /// <summary>
    /// İşlem zamanı (UTC)
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Kullanılan model (örn: gpt-4, text-embedding-ada-002)
    /// </summary>
    public string? Model { get; set; }

    // Navigation Properties
    /// <summary>
    /// İlişkili workspace (varsa)
    /// </summary>
    public virtual Workspace? Workspace { get; set; }

    /// <summary>
    /// İlişkili chat session (varsa)
    /// </summary>
    public virtual ChatSession? Session { get; set; }
}
