using DocuBrainAI.Application.Common.Interfaces;

namespace DocuBrainAI.Infrastructure.AI;

/// <summary>
/// Vektör veritabanı servisi - Pinecone, Qdrant veya pgvector implementasyonu
/// Bu versiyon in-memory (proof of concept) - Production'da gerçek vektör DB kullanılmalı
/// </summary>
public class InMemoryVectorService : IVectorService
{
    // In-memory vektör deposu (POC için)
    // Production: Pinecone, Qdrant, pgvector, Weaviate kullanın
    private readonly Dictionary<Guid, List<VectorData>> _vectorStore = new();
    private readonly SemaphoreSlim _lock = new(1, 1);

    public async Task UpsertVectorsAsync(
        Guid documentId,
        IEnumerable<VectorData> vectors,
        CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken);
        try
        {
            _vectorStore[documentId] = vectors.ToList();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<IEnumerable<SearchResult>> SearchSimilarAsync(
        float[] queryVector,
        int topK = 5,
        Guid? documentId = null,
        CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken);
        try
        {
            var results = new List<SearchResult>();

            // Filtreleme
            var vectorsToSearch = documentId.HasValue
                ? _vectorStore.ContainsKey(documentId.Value)
                    ? _vectorStore[documentId.Value]
                    : new List<VectorData>()
                : _vectorStore.Values.SelectMany(v => v).ToList();

            // Cosine similarity hesapla
            foreach (var vectorData in vectorsToSearch)
            {
                var similarity = CosineSimilarity(queryVector, vectorData.Embedding);

                results.Add(new SearchResult
                {
                    Id = vectorData.Id,
                    Text = vectorData.Text,
                    Score = similarity,
                    ChunkIndex = vectorData.ChunkIndex,
                    Metadata = vectorData.Metadata
                });
            }

            // En yüksek skordan düşüğe sırala ve topK al
            return results
                .OrderByDescending(r => r.Score)
                .Take(topK)
                .ToList();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task DeleteVectorsByDocumentIdAsync(
        Guid documentId,
        CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken);
        try
        {
            _vectorStore.Remove(documentId);
        }
        finally
        {
            _lock.Release();
        }
    }

    /// <summary>
    /// Cosine similarity hesapla
    /// </summary>
    private float CosineSimilarity(float[] vectorA, float[] vectorB)
    {
        if (vectorA.Length != vectorB.Length)
            throw new ArgumentException("Vektör boyutları eşleşmiyor");

        float dotProduct = 0;
        float magnitudeA = 0;
        float magnitudeB = 0;

        for (int i = 0; i < vectorA.Length; i++)
        {
            dotProduct += vectorA[i] * vectorB[i];
            magnitudeA += vectorA[i] * vectorA[i];
            magnitudeB += vectorB[i] * vectorB[i];
        }

        magnitudeA = (float)Math.Sqrt(magnitudeA);
        magnitudeB = (float)Math.Sqrt(magnitudeB);

        if (magnitudeA == 0 || magnitudeB == 0)
            return 0;

        return dotProduct / (magnitudeA * magnitudeB);
    }
}


/* 
 * PRODUCTION İÇİN PINECONE IMPLEMENTATION ÖRNEĞİ:
 * 
 * using Pinecone;
 * 
 * public class PineconeVectorService : IVectorService
 * {
 *     private readonly PineconeClient _client;
 *     private readonly string _indexName;
 *     
 *     public PineconeVectorService(string apiKey, string environment, string indexName)
 *     {
 *         _client = new PineconeClient(apiKey, environment);
 *         _indexName = indexName;
 *     }
 *     
 *     public async Task UpsertVectorsAsync(Guid documentId, IEnumerable<VectorData> vectors, ...)
 *     {
 *         var index = _client.Index(_indexName);
 *         var pineconeVectors = vectors.Select(v => new Vector
 *         {
 *             Id = v.Id,
 *             Values = v.Embedding,
 *             Metadata = new Dictionary<string, string> 
 *             { 
 *                 ["document_id"] = documentId.ToString(),
 *                 ["text"] = v.Text,
 *                 ["chunk_index"] = v.ChunkIndex.ToString()
 *             }
 *         });
 *         
 *         await index.UpsertAsync(pineconeVectors);
 *     }
 *     
 *     // ... diğer metodlar
 * }
 */
