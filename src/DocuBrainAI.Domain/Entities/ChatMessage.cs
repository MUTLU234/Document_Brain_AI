using DocuBrainAI.Domain.Common;
using DocuBrainAI.Domain.Enums;

namespace DocuBrainAI.Domain.Entities;

/// <summary>
/// ChatMessage - Sohbet oturumundaki tekil mesaj
/// </summary>
public class ChatMessage : BaseEntity
{
    /// <summary>
    /// Ait olduğu sohbet oturumu ID
    /// </summary>
    public Guid SessionId { get; set; }

    /// <summary>
    /// Mesaj rolü (User/Assistant/System)
    /// </summary>
    public MessageRole Role { get; set; }

    /// <summary>
    /// Mesaj içeriği
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Bu mesaj için kullanılan token sayısı
    /// </summary>
    public int TokenCount { get; set; }

    /// <summary>
    /// Mesaj gönderim zamanı
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// RAG bağlamında kullanılan chunk'ların ID'leri (JSON array)
    /// </summary>
    public string? RetrievedChunks { get; set; }

    // Navigation Properties
    /// <summary>
    /// Ait olduğu sohbet oturumu
    /// </summary>
    public virtual ChatSession Session { get; set; } = null!;
}
