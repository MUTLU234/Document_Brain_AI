using MediatR;

namespace DocuBrainAI.Application.Features.Documents.Queries.QueryDocument;

/// <summary>
/// RAG tabanlı döküman sorgulama query'si
/// </summary>
public class QueryDocumentQuery : IRequest<QueryDocumentResponse>
{
    /// <summary>
    /// Sorgulanacak döküman ID
    /// </summary>
    public Guid DocumentId { get; set; }

    /// <summary>
    /// Kullanıcı sorusu
    /// </summary>
    public string Question { get; set; } = string.Empty;

    /// <summary>
    /// Chat session ID (varsa devam eden sohbet)
    /// </summary>
    public Guid? SessionId { get; set; }

    /// <summary>
    /// Kullanıcı ID
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Kaç chunk getirilecek (varsayılan: 5)
    /// </summary>
    public int TopK { get; set; } = 5;

    /// <summary>
    /// Hibrit arama kullanılsın mı? (vector + full-text)
    /// </summary>
    public bool UseHybridSearch { get; set; } = true;
}

/// <summary>
/// Sorgulama cevabı
/// </summary>
public class QueryDocumentResponse
{
    public string Answer { get; set; } = string.Empty;
    public Guid? SessionId { get; set; }
    public Guid MessageId { get; set; }
    public int TokensUsed { get; set; }
    public decimal EstimatedCost { get; set; }
    public IEnumerable<string> SourceChunks { get; set; } = new List<string>();
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
}
