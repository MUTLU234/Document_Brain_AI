using DocuBrainAI.Domain.Common;

namespace DocuBrainAI.Domain.Entities;

/// <summary>
/// Document - Yüklenen PDF dökümanları temsil eder
/// </summary>
public class Document : BaseEntity
{
    /// <summary>
    /// Dosya adı (uzantı ile)
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// Dosyanın depolandığı fiziksel yol veya URL
    /// </summary>
    public string FilePath { get; set; } = string.Empty;

    /// <summary>
    /// MIME tipi (örn: application/pdf)
    /// </summary>
    public string ContentType { get; set; } = "application/pdf";

    /// <summary>
    /// Dosya boyutu (byte)
    /// </summary>
    public long FileSize { get; set; }

    /// <summary>
    /// Ait olduğu workspace ID
    /// </summary>
    public Guid WorkspaceId { get; set; }

    /// <summary>
    /// Döküman işlendi mi? (parçalama ve embedding tamamlandı mı)
    /// </summary>
    public bool IsProcessed { get; set; } = false;

    /// <summary>
    /// Vektör veritabanındaki koleksiyon/namespace ID
    /// </summary>
    public string? VectorId { get; set; }

    /// <summary>
    /// Kaç parçaya (chunk) bölündü
    /// </summary>
    public int ChunkCount { get; set; } = 0;

    /// <summary>
    /// Döküman işleme tamamlanma tarihi
    /// </summary>
    public DateTime? ProcessedDate { get; set; }

    /// <summary>
    /// İşleme hatası varsa hata mesajı
    /// </summary>
    public string? ProcessingError { get; set; }

    // Navigation Properties
    /// <summary>
    /// Ait olduğu workspace
    /// </summary>
    public virtual Workspace Workspace { get; set; } = null!;

    /// <summary>
    /// Bu döküman hakkında yapılan sohbet oturumları
    /// </summary>
    public virtual ICollection<ChatSession> ChatSessions { get; set; } = new List<ChatSession>();
}
