using MediatR;

namespace DocuBrainAI.Application.Features.Documents.Commands.UploadDocument;

/// <summary>
/// Döküman yükleme komutu
/// </summary>
public class UploadDocumentCommand : IRequest<UploadDocumentResponse>
{
    public Guid WorkspaceId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public Stream FileStream { get; set; } = Stream.Null;
    public string ContentType { get; set; } = "application/pdf";
    public long FileSize { get; set; }
    public string UserId { get; set; } = string.Empty;
}

/// <summary>
/// Yükleme cevabı
/// </summary>
public class UploadDocumentResponse
{
    public Guid DocumentId { get; set; }
    public string Message { get; set; } = string.Empty;
    public bool IsSuccess { get; set; }
}
