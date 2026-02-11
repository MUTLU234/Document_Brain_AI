namespace DocuBrainAI.Application.Common.Interfaces;

/// <summary>
/// Döküman parçalama (chunking) servisi - Akıllı semantic chunking ile
/// </summary>
public interface IDocumentChunkingService
{
    /// <summary>
    /// PDF dökümanını akıllı bir şekilde parçalara ayır
    /// Recursive Character Splitting kullanır
    /// </summary>
    /// <param name="filePath">PDF dosya yolu</param>
    /// <param name="chunkSize">Her parçanın maksimum karakter sayısı (varsayılan: 1000)</param>
    /// <param name="chunkOverlap">Parçalar arası çakışma miktarı (varsayılan: 200)</param>
    /// <param name="cancellationToken">İptal token'ı</param>
    /// <returns>Parçalara ayrılmış metin listesi</returns>
    Task<IEnumerable<DocumentChunk>> ChunkDocumentAsync(
        string filePath,
        int chunkSize = 1000,
        int chunkOverlap = 200,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Metin çıkarma (PDF'den)
    /// </summary>
    /// <param name="filePath">PDF dosya yolu</param>
    /// <param name="cancellationToken">İptal token'ı</param>
    /// <returns>Çıkarılan tam metin</returns>
    Task<string> ExtractTextFromPdfAsync(
        string filePath,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Döküman parçası
/// </summary>
public class DocumentChunk
{
    public int Index { get; set; }
    public string Text { get; set; } = string.Empty;
    public int PageNumber { get; set; }
    public int CharacterCount { get; set; }
    public Dictionary<string, string> Metadata { get; set; } = new();
}
