namespace DocuBrainAI.Domain.Common;

/// <summary>
/// Tüm entity'ler için temel sınıf - ortak özellikler ve audit alanları
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Benzersiz tanımlayıcı
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Kaydın oluşturulma tarihi (UTC)
    /// </summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Kaydın son güncellenme tarihi (UTC)
    /// </summary>
    public DateTime? UpdatedDate { get; set; }

    /// <summary>
    /// Kaydın silinip silinmediği (Soft Delete)
    /// </summary>
    public bool IsDeleted { get; set; } = false;

    /// <summary>
    /// Kaydın silinme tarihi (UTC)
    /// </summary>
    public DateTime? DeletedDate { get; set; }
}
