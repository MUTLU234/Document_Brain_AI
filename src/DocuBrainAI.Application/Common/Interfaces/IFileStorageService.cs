namespace DocuBrainAI.Application.Common.Interfaces;

/// <summary>
/// Dosya depolama servisi - Local veya Azure Blob Storage
/// </summary>
public interface IFileStorageService
{
    /// <summary>
    /// Dosyayı yükle ve depolama yolunu döndür
    /// </summary>
    /// <param name="fileName">Dosya adı</param>
    /// <param name="fileStream">Dosya stream'i</param>
    /// <param name="contentType">MIME tipi</param>
    /// <param name="cancellationToken">İptal token'ı</param>
    /// <returns>Depolanan dosyanın yolu veya URL</returns>
    Task<string> UploadFileAsync(
        string fileName,
        Stream fileStream,
        string contentType,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Dosyayı indir
    /// </summary>
    /// <param name="filePath">Dosya yolu veya URL</param>
    /// <param name="cancellationToken">İptal token'ı</param>
    /// <returns>Dosya stream'i</returns>
    Task<Stream> DownloadFileAsync(
        string filePath,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Dosyayı sil
    /// </summary>
    /// <param name="filePath">Dosya yolu veya URL</param>
    /// <param name="cancellationToken">İptal token'ı</param>
    Task DeleteFileAsync(
        string filePath,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Dosyanın var olup olmadığını kontrol et
    /// </summary>
    /// <param name="filePath">Dosya yolu veya URL</param>
    /// <param name="cancellationToken">İptal token'ı</param>
    /// <returns>Dosya var mı?</returns>
    Task<bool> FileExistsAsync(
        string filePath,
        CancellationToken cancellationToken = default);
}
