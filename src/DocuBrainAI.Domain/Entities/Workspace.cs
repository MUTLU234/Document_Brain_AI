using DocuBrainAI.Domain.Common;

namespace DocuBrainAI.Domain.Entities;

/// <summary>
/// Workspace - Kullanıcıların dökümanlarını grupladığı çalışma alanı
/// </summary>
public class Workspace : BaseEntity
{
    /// <summary>
    /// Workspace adı
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Workspace açıklaması
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Workspace sahibinin kullanıcı ID'si
    /// </summary>
    public string OwnerId { get; set; } = string.Empty;

    // Navigation Properties
    /// <summary>
    /// Bu workspace'e ait dökümanlar
    /// </summary>
    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();

    /// <summary>
    /// Bu workspace'e ait token kullanım kayıtları
    /// </summary>
    public virtual ICollection<TokenUsage> TokenUsages { get; set; } = new List<TokenUsage>();
}
