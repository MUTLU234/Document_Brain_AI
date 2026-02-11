namespace DocuBrainAI.Application.Common.Interfaces;

/// <summary>
/// Vektör veritabanı işlemleri için servis interface'i
/// Pinecone, Qdrant veya pgvector ile kullanılabilir
/// </summary>
public interface IVectorService
{
    /// <summary>
    /// Vektörleri veritabanına ekle veya güncelle
    /// </summary>
    /// <param name="documentId">Döküman ID</param>
    /// <param name="vectors">Vektör listesi (embedding + metadata)</param>
    /// <param name="cancellationToken">İptal token'ı</param>
    Task UpsertVectorsAsync(
        Guid documentId,
        IEnumerable<VectorData> vectors,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Benzer vektörleri ara (Semantic Search)
    /// </summary>
    /// <param name="queryVector">Sorgu vektörü</param>
    /// <param name="topK">Döndürülecek sonuç sayısı</param>
    /// <param name="documentId">Filtreleme için döküman ID (opsiyonel)</param>
    /// <param name="cancellationToken">İptal token'ı</param>
    /// <returns>Benzerlik skorları ile chunk'lar</returns>
    Task<IEnumerable<SearchResult>> SearchSimilarAsync(
        float[] queryVector,
        int topK = 5,
        Guid? documentId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Belirli bir dökümana ait tüm vektörleri sil
    /// </summary>
    /// <param name="documentId">Döküman ID</param>
    /// <param name="cancellationToken">İptal token'ı</param>
    Task DeleteVectorsByDocumentIdAsync(
        Guid documentId,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Vektör verisi (embedding + metadata)
/// </summary>
public class VectorData
{
    public string Id { get; set; } = string.Empty;
    public float[] Embedding { get; set; } = Array.Empty<float>();
    public string Text { get; set; } = string.Empty;
    public int ChunkIndex { get; set; }
    public Dictionary<string, string> Metadata { get; set; } = new();
}

/// <summary>
/// Arama sonucu
/// </summary>
public class SearchResult
{
    public string Id { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public float Score { get; set; }
    public int ChunkIndex { get; set; }
    public Dictionary<string, string> Metadata { get; set; } = new();
}
