using DocuBrainAI.Application.Common.Interfaces;
using Microsoft.SemanticKernel.Embeddings;
using Microsoft.SemanticKernel;

namespace DocuBrainAI.Infrastructure.AI;

/// <summary>
/// Semantic Kernel kullanarak embedding servisi
/// OpenAI text-embedding-ada-002 veya Azure OpenAI ile çalışır
/// </summary>
public class SemanticKernelEmbeddingService : IEmbeddingService
{
    private readonly ITextEmbeddingGenerationService _embeddingService;
    private readonly int _embeddingDimension;

    public SemanticKernelEmbeddingService(ITextEmbeddingGenerationService embeddingService)
    {
        _embeddingService = embeddingService;
        // text-embedding-ada-002 için 1536 boyut
        // text-embedding-3-small için 1536 boyut
        // text-embedding-3-large için 3072 boyut
        _embeddingDimension = 1536; // Varsayılan
    }

    public int EmbeddingDimension => _embeddingDimension;

    public async Task<IEnumerable<float[]>> GenerateEmbeddingsAsync(
        IEnumerable<string> texts,
        CancellationToken cancellationToken = default)
    {
        var embeddings = new List <float[]>();

        foreach (var text in texts)
        {
            var embedding = await GenerateEmbeddingAsync(text, cancellationToken);
            embeddings.Add(embedding);
        }

        return embeddings;
    }

    public async Task<float[]> GenerateEmbeddingAsync(
        string text,
        CancellationToken cancellationToken = default)
    {
        // Boş metin kontrolü
        if (string.IsNullOrWhiteSpace(text))
        {
            return new float[_embeddingDimension];
        }

        // Semantic Kernel ile embedding oluştur
        var embedding = await _embeddingService.GenerateEmbeddingAsync(text, cancellationToken:cancellationToken);
        
        // ReadOnlyMemory<float> to float[] conversion
        return embedding.ToArray();
    }
}
