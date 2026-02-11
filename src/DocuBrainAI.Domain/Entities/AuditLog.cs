using DocuBrainAI.Domain.Common;

namespace DocuBrainAI.Domain.Entities;

/// <summary>
/// AuditLog - Güvenlik ve uyumluluk için denetim kaydı
/// </summary>
public class AuditLog : BaseEntity
{
    /// <summary>
    /// İşlemi yapan kullanıcı ID
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Yapılan işlem (örn: DocumentUploaded, DocumentQueried, WorkspaceCreated)
    /// </summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>
    /// İşlem yapılan kaynak tipi (örn: Document, Workspace, ChatSession)
    /// </summary>
    public string ResourceType { get; set; } = string.Empty;

    /// <summary>
    /// İşlem yapılan kaynağın ID'si
    /// </summary>
    public string ResourceId { get; set; } = string.Empty;

    /// <summary>
    /// İşlem zamanı (UTC)
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Kullanıcının IP adresi
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// Kullanıcının User-Agent bilgisi
    /// </summary>
    public string? UserAgent { get; set; }

    /// <summary>
    /// Ek metadata (JSON formatında)
    /// </summary>
    public string? AdditionalData { get; set; }

    /// <summary>
    /// İşlem başarılı mı?
    /// </summary>
    public bool IsSuccess { get; set; } = true;

    /// <summary>
    /// Hata mesajı (varsa)
    /// </summary>
    public string? ErrorMessage { get; set; }
}
