namespace DocuBrainAI.Domain.Enums;

/// <summary>
/// Chat mesaj rolü
/// </summary>
public enum MessageRole
{
    /// <summary>
    /// Kullanıcı mesajı
    /// </summary>
    User = 0,

    /// <summary>
    /// AI asistan mesajı
    /// </summary>
    Assistant = 1,

    /// <summary>
    /// Sistem mesajı
    /// </summary>
    System = 2
}
