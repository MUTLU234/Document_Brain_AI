namespace DocuBrainAI.Application.Common.Interfaces;

/// <summary>
/// Embedding (vektöre dönüştürme) servisi - Microsoft Semantic Kernel ile
/// </summary>
public interface IEmbeddingService
{
    /// <summary>
    /// Metin listesini vektörlere dönüştür (batch işlem)
    /// </summary>
    /// <param name="texts">Metin listesi</param>
    /// <param name="cancellationToken">İptal token'ı</param>
    /// <returns>Her metin için embedding vektörü</returns>
    Task<IEnumerable<float[]>> GenerateEmbeddingsAsync(
        IEnumerable<string> texts,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Tek bir metni vektöre dönüştür
    /// </summary>
    /// <param name="text">Metin</param>
    /// <param name="cancellationToken">İptal token'ı</param>
    /// <returns>Embedding vektörü</returns>
    Task<float[]> GenerateEmbeddingAsync(
        string text,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Kullanılan embedding modelinin boyutu
    /// </summary>
    int EmbeddingDimension { get; }
}
