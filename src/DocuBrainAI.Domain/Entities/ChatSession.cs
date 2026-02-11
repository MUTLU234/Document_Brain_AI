using DocuBrainAI.Domain.Common;

namespace DocuBrainAI.Domain.Entities;

/// <summary>
/// ChatSession - Bir döküman hakkındaki sohbet oturumu
/// </summary>
public class ChatSession : BaseEntity
{
    /// <summary>
    /// Sohbet yapılan döküman ID
    /// </summary>
    public Guid DocumentId { get; set; }

    /// <summary>
    /// Sohbeti başlatan kullanıcı ID
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Oturum başlığı (opsiyonel)
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// Son mesaj zamanı
    /// </summary>
    public DateTime? LastMessageDate { get; set; }

    // Navigation Properties
    /// <summary>
    /// İlgili döküman
    /// </summary>
    public virtual Document Document { get; set; } = null!;

    /// <summary>
    /// Bu oturumdaki tüm mesajlar
    /// </summary>
    public virtual ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();

    /// <summary>
    /// Bu oturum için token kullanım kayıtları
    /// </summary>
    public virtual ICollection<TokenUsage> TokenUsages { get; set; } = new List<TokenUsage>();
}
