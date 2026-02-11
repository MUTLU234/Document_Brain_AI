namespace DocuBrainAI.Domain.Enums;

/// <summary>
/// Token kullanım işlem tipleri
/// </summary>
public enum OperationType
{
    /// <summary>
    /// Embedding oluşturma (vektöre dönüştürme)
    /// </summary>
    Embedding = 0,

    /// <summary>
    /// LLM completion (soru-cevap)
    /// </summary>
    Completion = 1,

    /// <summary>
    /// Chatbot konuşması
    /// </summary>
    Chat = 2,

    /// <summary>
    /// Döküman özetleme
    /// </summary>
    Summarization = 3,

    /// <summary>
    /// Diğer işlemler
    /// </summary>
    Other = 99
}
