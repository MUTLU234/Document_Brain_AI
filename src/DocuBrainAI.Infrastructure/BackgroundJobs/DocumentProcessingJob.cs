using DocuBrainAI.Application.Common.Interfaces;
using DocuBrainAI.Domain.Entities;
using DocuBrainAI.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace DocuBrainAI.Infrastructure.BackgroundJobs;

/// <summary>
/// Hangfire background job - Döküman işleme
/// 1. PDF'den metin çıkar
/// 2. Akıllı parçalama yap (chunking)
/// 3. Her parça için embedding oluştur
/// 4. Vektör veritabanına kaydet
/// 5. Document.IsProcessed = true
/// </summary>
public class DocumentProcessingJob
{
    private readonly IApplicationDbContext _context;
    private readonly IDocumentChunkingService _chunkingService;
    private readonly IEmbeddingService _embeddingService;
    private readonly IVectorService _vectorService;
    private readonly ILogger<DocumentProcessingJob> _logger;

    public DocumentProcessingJob(
        IApplicationDbContext context,
        IDocumentChunkingService chunkingService,
        IEmbeddingService embeddingService,
        IVectorService vectorService,
        ILogger<DocumentProcessingJob> logger)
    {
        _context = context;
        _chunkingService = chunkingService;
        _embeddingService = embeddingService;
        _vectorService = vectorService;
        _logger = logger;
    }

    public async Task ProcessAsync(Guid documentId)
    {
        try
        {
            _logger.LogInformation("Döküman işleme başladı: {DocumentId}", documentId);

            // 1. Dökümanı getir
            var document = _context.Documents
                .AsQueryable()
                .FirstOrDefault(d => d.Id == documentId);

            if (document == null)
            {
                _logger.LogError("Döküman bulunamadı: {DocumentId}", documentId);
                return;
            }

            // 2. PDF'den metin çıkar ve parçala
            var chunks = await _chunkingService.ChunkDocumentAsync(
                document.FilePath,
                chunkSize: 1000,
                chunkOverlap: 200);

            _logger.LogInformation("Döküman {ChunkCount} parçaya bölündü", chunks.Count());

            // 3. Her parça için embedding oluştur
            var vectorDataList = new List<VectorData>();

            foreach (var chunk in chunks)
            {
                var embedding = await _embeddingService.GenerateEmbeddingAsync(chunk.Text);

                var vectorData = new VectorData
                {
                    Id = $"{documentId}_{chunk.Index}",
                    Embedding = embedding,
                    Text = chunk.Text,
                    ChunkIndex = chunk.Index,
                    Metadata = new Dictionary<string, string>
                    {
                        ["document_id"] = documentId.ToString(),
                        ["chunk_index"] = chunk.Index.ToString(),
                        ["character_count"] = chunk.CharacterCount.ToString(),
                        ["page_number"] = chunk.PageNumber.ToString()
                    }
                };

                vectorDataList.Add(vectorData);
            }

            _logger.LogInformation("{VectorCount} embedding oluşturuldu", vectorDataList.Count);

            // 4. Vektörleri veritabanına kaydet
            await _vectorService.UpsertVectorsAsync(documentId, vectorDataList);

            _logger.LogInformation("Vektörler veritabanına kaydedildi");

            // 5. Document güncelle
            document.IsProcessed = true;
            document.ChunkCount = chunks.Count();
            document.VectorId = documentId.ToString();
            document.ProcessedDate = DateTime.UtcNow;
            document.ProcessingError = null;

            await _context.SaveChangesAsync();

            // 6. Token kullanımını kaydet
            var totalTokens = chunks.Count() * _embeddingService.EmbeddingDimension;
            var tokenUsage = new TokenUsage
            {
                Id = Guid.NewGuid(),
                UserId = "system", // Background job
                WorkspaceId = document.WorkspaceId,
                OperationType = OperationType.Embedding,
                TokenCount = totalTokens,
                Cost = (totalTokens / 1000.0m) * 0.0001m, // Örnek: $0.0001 per 1K tokens
                Model = "text-embedding-ada-002",
                Timestamp = DateTime.UtcNow
            };

            // _context.TokenUsages.Add(tokenUsage);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Döküman işleme tamamlandı: {DocumentId}", documentId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Döküman işleme hatası: {DocumentId}", documentId);

            // Hata durumunda document güncelle
            var document = _context.Documents
                .AsQueryable()
                .FirstOrDefault(d => d.Id == documentId);

            if (document != null)
            {
                document.IsProcessed = false;
                document.ProcessingError = ex.Message;
                await _context.SaveChangesAsync();
            }

            throw; // Hangfire retry için
        }
    }
}
