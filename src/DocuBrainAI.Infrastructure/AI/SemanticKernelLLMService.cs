using DocuBrainAI.Application.Common.Interfaces;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

namespace DocuBrainAI.Infrastructure.AI;

/// <summary>
/// Semantic Kernel kullanarak LLM servisi
/// GPT-4, GPT-3.5-turbo veya Azure OpenAI ile çalışır
/// </summary>
public class SemanticKernelLLMService : ILLMService
{
    private readonly Kernel _kernel;
    private readonly IChatCompletionService _chatService;

    // Token fiyatları (USD - Örnek: GPT-4-turbo)
    private const decimal PROMPT_TOKEN_COST = 0.00001m; // $0.01 / 1K tokens
    private const decimal COMPLETION_TOKEN_COST = 0.00003m; // $0.03 / 1K tokens

    public SemanticKernelLLMService(Kernel kernel, IChatCompletionService chatService)
    {
        _kernel = kernel;
        _chatService = chatService;
    }

    public async Task<LLMResponse> GenerateCompletionAsync(
        string prompt,
        CancellationToken cancellationToken = default)
    {
        var chatHistory = new ChatHistory();
        chatHistory.AddUserMessage(prompt);

        var result = await _chatService.GetChatMessageContentAsync(
            chatHistory,
            cancellationToken: cancellationToken);

        // Token bilgisi metadata'dan gelir
        var metadata = result.Metadata;
        var promptTokens = metadata?.ContainsKey("PromptTokens") == true 
            ? Convert.ToInt32(metadata["PromptTokens"]) 
            : EstimateTokenCount(prompt);
        
        var completionTokens = metadata?.ContainsKey("CompletionTokens") == true 
            ? Convert.ToInt32(metadata["CompletionTokens"]) 
            : EstimateTokenCount(result.Content ?? string.Empty);

        var totalTokens = promptTokens + completionTokens;
        var cost = CalculateCost(promptTokens, completionTokens);

        return new LLMResponse
        {
            Content = result.Content ?? string.Empty,
            PromptTokens = promptTokens,
            CompletionTokens = completionTokens,
            TotalTokens = totalTokens,
            EstimatedCost = cost,
            Model = result.ModelId ?? "gpt-4"
        };
    }

    public async Task<LLMResponse> QueryWithContextAsync(
        string query,
        IEnumerable<string> contextChunks,
        string? systemPrompt = null,
        CancellationToken cancellationToken = default)
    {
        var chatHistory = new ChatHistory();

        // Sistem prompt'u ekle
        if (!string.IsNullOrEmpty(systemPrompt))
        {
            chatHistory.AddSystemMessage(systemPrompt);
        }

        // Bağlam chunk'larını birleştir
        var context = string.Join("\n\n---\n\n", contextChunks);

        // RAG prompt tasarımı
        var ragPrompt = $@"Aşağıdaki döküman içeriğine dayanarak soruyu cevapla:

DÖKÜMAN İÇERİĞİ:
{context}

SORU:
{query}

CEVAP:";

        chatHistory.AddUserMessage(ragPrompt);

        var result = await _chatService.GetChatMessageContentAsync(
            chatHistory,
            cancellationToken: cancellationToken);

        // Token bilgisi
        var metadata = result.Metadata;
        var promptTokens = metadata?.ContainsKey("PromptTokens") == true 
            ? Convert.ToInt32(metadata["PromptTokens"]) 
            : EstimateTokenCount(ragPrompt + (systemPrompt ?? ""));
        
        var completionTokens = metadata?.ContainsKey("CompletionTokens") == true 
            ? Convert.ToInt32(metadata["CompletionTokens"]) 
            : EstimateTokenCount(result.Content ?? string.Empty);

        var totalTokens = promptTokens + completionTokens;
        var cost = CalculateCost(promptTokens, completionTokens);

        return new LLMResponse
        {
            Content = result.Content ?? string.Empty,
            PromptTokens = promptTokens,
            CompletionTokens = completionTokens,
            TotalTokens = totalTokens,
            EstimatedCost = cost,
            Model = result.ModelId ?? "gpt-4"
        };
    }

    public async Task<LLMResponse> ChatCompletionAsync(
        IEnumerable<ChatMessageDto> messages,
        CancellationToken cancellationToken = default)
    {
        var chatHistory = new ChatHistory();

        foreach (var message in messages)
        {
            switch (message.Role.ToLower())
            {
                case "system":
                    chatHistory.AddSystemMessage(message.Content);
                    break;
                case "user":
                    chatHistory.AddUserMessage(message.Content);
                    break;
                case "assistant":
                    chatHistory.AddAssistantMessage(message.Content);
                    break;
            }
        }

        var result = await _chatService.GetChatMessageContentAsync(
            chatHistory,
            cancellationToken: cancellationToken);

        // Token bilgisi
        var metadata = result.Metadata;
        var allMessages = string.Join("\n", messages.Select(m => m.Content));
        var promptTokens = metadata?.ContainsKey("PromptTokens") == true 
            ? Convert.ToInt32(metadata["PromptTokens"]) 
            : EstimateTokenCount(allMessages);
        
        var completionTokens = metadata?.ContainsKey("CompletionTokens") == true 
            ? Convert.ToInt32(metadata["CompletionTokens"]) 
            : EstimateTokenCount(result.Content ?? string.Empty);

        var totalTokens = promptTokens + completionTokens;
        var cost = CalculateCost(promptTokens, completionTokens);

        return new LLMResponse
        {
            Content = result.Content ?? string.Empty,
            PromptTokens = promptTokens,
            CompletionTokens = completionTokens,
            TotalTokens = totalTokens,
            EstimatedCost = cost,
            Model = result.ModelId ?? "gpt-4"
        };
    }

    /// <summary>
    /// Token sayısını tahmin et (basit: 1 token ≈ 4 karakter)
    /// </summary>
    private int EstimateTokenCount(string text)
    {
        return (int)Math.Ceiling(text.Length / 4.0);
    }

    /// <summary>
    /// Maliyet hesapla
    /// </summary>
    private decimal CalculateCost(int promptTokens, int completionTokens)
    {
        var promptCost = (promptTokens / 1000.0m) * PROMPT_TOKEN_COST;
        var completionCost = (completionTokens / 1000.0m) * COMPLETION_TOKEN_COST;
        return promptCost + completionCost;
    }
}
