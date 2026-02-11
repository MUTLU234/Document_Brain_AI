namespace DocuBrainAI.Application.Common.Interfaces;

/// <summary>
/// LLM (Large Language Model) servisi - RAG sorguları için
/// </summary>
public interface ILLMService
{
    /// <summary>
    /// Basit completion isteği (context olmadan)
    /// </summary>
    /// <param name="prompt">Prompt</param>
    /// <param name="cancellationToken">İptal token'ı</param>
    /// <returns>LLM cevabı ve token bilgisi</returns>
    Task<LLMResponse> GenerateCompletionAsync(
        string prompt,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// RAG tabanlı sorgulama - bağlam (context) ile
    /// </summary>
    /// <param name="query">Kullanıcı sorusu</param>
    /// <param name="contextChunks">Alınan döküman parçaları</param>
    /// <param name="systemPrompt">Sistem prompt'u (opsiyonel)</param>
    /// <param name="cancellationToken">İptal token'ı</param>
    /// <returns>LLM cevabı ve token bilgisi</returns>
    Task<LLMResponse> QueryWithContextAsync(
        string query,
        IEnumerable<string> contextChunks,
        string? systemPrompt = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Sohbet tamamlama (chat history ile)
    /// </summary>
    /// <param name="messages">Mesaj geçmişi</param>
    /// <param name="cancellationToken">İptal token'ı</param>
    /// <returns>LLM cevabı ve token bilgisi</returns>
    Task<LLMResponse> ChatCompletionAsync(
        IEnumerable<ChatMessageDto> messages,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// LLM cevap DTO
/// </summary>
public class LLMResponse
{
    public string Content { get; set; } = string.Empty;
    public int PromptTokens { get; set; }
    public int CompletionTokens { get; set; }
    public int TotalTokens { get; set; }
    public decimal EstimatedCost { get; set; }
    public string Model { get; set; } = string.Empty;
}

/// <summary>
/// Chat mesaj DTO
/// </summary>
public class ChatMessageDto
{
    public string Role { get; set; } = string.Empty; // "user", "assistant", "system"
    public string Content { get; set; } = string.Empty;
}
