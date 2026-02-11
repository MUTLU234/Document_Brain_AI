using MediatR;
using DocuBrainAI.Application.Common.Interfaces;
using DocuBrainAI.Domain.Entities;
using DocuBrainAI.Domain.Enums;

namespace DocuBrainAI.Application.Features.Documents.Queries.QueryDocument;

/// <summary>
/// RAG tabanlı döküman sorgulama handler'ı
/// 1. Soruyu embedding'e dönüştür
/// 2. Vektör benzerlik araması yap
/// 3. (Opsiyonel) PostgreSQL full-text search ile hibrit arama
/// 4. En ilgili chunk'ları al
/// 5. LLM'e bağlam ile birlikte sor
/// 6. Cevabı döndür ve kaydet
/// </summary>
public class QueryDocumentQueryHandler : IRequestHandler<QueryDocumentQuery, QueryDocumentResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IEmbeddingService _embeddingService;
    private readonly IVectorService _vectorService;
    private readonly ILLMService _llmService;

    public QueryDocumentQueryHandler(
        IApplicationDbContext context,
        IEmbeddingService embeddingService,
        IVectorService vectorService,
        ILLMService llmService)
    {
        _context = context;
        _embeddingService = embeddingService;
        _vectorService = vectorService;
        _llmService = llmService;
    }

    public async Task<QueryDocumentResponse> Handle(
        QueryDocumentQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            // 1. Döküman kontrolü
            var document = _context.Documents
                .AsQueryable()
                .FirstOrDefault(d => d.Id == request.DocumentId && !d.IsDeleted);

            if (document == null)
            {
                return new QueryDocumentResponse
                {
                    IsSuccess = false,
                    ErrorMessage = "Döküman bulunamadı"
                };
            }

            if (!document.IsProcessed)
            {
                return new QueryDocumentResponse
                {
                    IsSuccess = false,
                    ErrorMessage = "Döküman henüz işlenmedi. Lütfen bekleyin."
                };
            }

            // 2. Chat session oluştur veya bul
            ChatSession session;
            if (request.SessionId.HasValue)
            {
                session = _context.ChatSessions
                    .AsQueryable()
                    .FirstOrDefault(s => s.Id == request.SessionId.Value)
                    ?? throw new Exception("Session bulunamadı");
            }
            else
            {
                session = new ChatSession
                {
                    Id = Guid.NewGuid(),
                    DocumentId = request.DocumentId,
                    UserId = request.UserId,
                    Title = request.Question.Length > 50 
                        ? request.Question.Substring(0, 50) + "..." 
                        : request.Question,
                    CreatedDate = DateTime.UtcNow
                };
                // _context.ChatSessions.Add(session);
            }

            // 3. Soruyu embedding'e dönüştür
            var questionEmbedding = await _embeddingService.GenerateEmbeddingAsync(
                request.Question,
                cancellationToken);

            // 4. Vektör benzerlik araması
            var vectorResults = await _vectorService.SearchSimilarAsync(
                questionEmbedding,
                topK: request.TopK,
                documentId: request.DocumentId,
                cancellationToken);

            // 5. Hibrit arama (opsiyonel - PostgreSQL full-text search)
            // TODO: PostgreSQL full-text search implementation
            // var fullTextResults = await PerformFullTextSearchAsync(request.Question, request.DocumentId);
            // var combinedResults = CombineSearchResults(vectorResults, fullTextResults);

            var retrievedChunks = vectorResults.Select(r => r.Text).ToList();

            if (!retrievedChunks.Any())
            {
                return new QueryDocumentResponse
                {
                    IsSuccess = false,
                    ErrorMessage = "İlgili içerik bulunamadı"
                };
            }

            // 6. LLM'e bağlam ile birlikte sor
            var systemPrompt = @"Sen bir döküman analiz asistanısın. 
Kullanıcının sorusunu verilen döküman parçalarına dayanarak cevapla. 
Eğer cevap döküman içeriğinde yoksa, bunu belirt.
Türkçe olarak doğru, net ve profesyonel cevap ver.";

            var llmResponse = await _llmService.QueryWithContextAsync(
                request.Question,
                retrievedChunks,
                systemPrompt,
                cancellationToken);

            // 7. Kullanıcı mesajını kaydet
            var userMessage = new ChatMessage
            {
                Id = Guid.NewGuid(),
                SessionId = session.Id,
                Role = MessageRole.User,
                Content = request.Question,
                TokenCount = llmResponse.PromptTokens,
                Timestamp = DateTime.UtcNow
            };

            // 8. AI cevabını kaydet
            var assistantMessage = new ChatMessage
            {
                Id = Guid.NewGuid(),
                SessionId = session.Id,
                Role = MessageRole.Assistant,
                Content = llmResponse.Content,
                TokenCount = llmResponse.CompletionTokens,
                Timestamp = DateTime.UtcNow,
                RetrievedChunks = System.Text.Json.JsonSerializer.Serialize(
                    vectorResults.Select(r => new { r.Id, r.Score }))
            };

            // 9. Token kullanımını kaydet
            var tokenUsage = new TokenUsage
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId,
                WorkspaceId = document.WorkspaceId,
                SessionId = session.Id,
                OperationType = OperationType.Chat,
                TokenCount = llmResponse.TotalTokens,
                PromptTokens = llmResponse.PromptTokens,
                CompletionTokens = llmResponse.CompletionTokens,
                Cost = llmResponse.EstimatedCost,
                Model = llmResponse.Model,
                Timestamp = DateTime.UtcNow
            };

            // _context.ChatMessages.Add(userMessage);
            // _context.ChatMessages.Add(assistantMessage);
            // _context.TokenUsages.Add(tokenUsage);
            
            session.LastMessageDate = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);

            // 10. Audit log
            var auditLog = new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId,
                Action = "DocumentQueried",
                ResourceType = "Document",
                ResourceId = request.DocumentId.ToString(),
                Timestamp = DateTime.UtcNow,
                IsSuccess = true,
                AdditionalData = System.Text.Json.JsonSerializer.Serialize(new
                {
                    Question = request.Question,
                    TokensUsed = llmResponse.TotalTokens,
                    Cost = llmResponse.EstimatedCost
                })
            };

            return new QueryDocumentResponse
            {
                Answer = llmResponse.Content,
                SessionId = session.Id,
                MessageId = assistantMessage.Id,
                TokensUsed = llmResponse.TotalTokens,
                EstimatedCost = llmResponse.EstimatedCost,
                SourceChunks = retrievedChunks,
                IsSuccess = true
            };
        }
        catch (Exception ex)
        {
            // Audit log - hata
            var auditLog = new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId,
                Action = "DocumentQueryFailed",
                ResourceType = "Document",
                ResourceId = request.DocumentId.ToString(),
                Timestamp = DateTime.UtcNow,
                IsSuccess = false,
                ErrorMessage = ex.Message
            };

            return new QueryDocumentResponse
            {
                IsSuccess = false,
                ErrorMessage = $"Sorgulama hatası: {ex.Message}"
            };
        }
    }
}
