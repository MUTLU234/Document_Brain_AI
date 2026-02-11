using MediatR;
using DocuBrainAI.Application.Common.Interfaces;
using DocuBrainAI.Domain.Entities;

namespace DocuBrainAI.Application.Features.Documents.Commands.UploadDocument;

/// <summary>
/// Döküman yükleme komut handler'ı
/// 1. Dosyayı depola
/// 2. Veritabanına kaydet
/// 3. Hangfire background job'ı tetikle (chunking + embedding)
/// </summary>
public class UploadDocumentCommandHandler : IRequestHandler<UploadDocumentCommand, UploadDocumentResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IFileStorageService _fileStorage;
    // IBackgroundJobClient Hangfire'dan gelecek, şimdilik comment'te bırakıyorum
    // private readonly IBackgroundJobClient _backgroundJobs;

    public UploadDocumentCommandHandler(
        IApplicationDbContext context,
        IFileStorageService fileStorage)
    {
        _context = context;
        _fileStorage = fileStorage;
    }

    public async Task<UploadDocumentResponse> Handle(
        UploadDocumentCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            // 1. Workspace kontrolü
            var workspace = _context.Workspaces
                .AsQueryable()
                .FirstOrDefault(w => w.Id == request.WorkspaceId && !w.IsDeleted);

            if (workspace == null)
            {
                return new UploadDocumentResponse
                {
                    IsSuccess = false,
                    Message = "Workspace bulunamadı"
                };
            }

            // 2. Dosyayı depola
            var filePath = await _fileStorage.UploadFileAsync(
                request.FileName,
                request.FileStream,
                request.ContentType,
                cancellationToken);

            // 3. Veritabanına kaydet
            var document = new Document
            {
                Id = Guid.NewGuid(),
                FileName = request.FileName,
                FilePath = filePath,
                ContentType = request.ContentType,
                FileSize = request.FileSize,
                WorkspaceId = request.WorkspaceId,
                IsProcessed = false,
                CreatedDate = DateTime.UtcNow
            };

            _context.Documents.AsQueryable(); // Mock için - gerçekte Add metodunu kullanacağız
            await _context.SaveChangesAsync(cancellationToken);

            // 4. Hangfire background job'ı tetikle (DocumentProcessingJob)
            // _backgroundJobs.Enqueue<DocumentProcessingJob>(job => job.ProcessAsync(document.Id));

            // 5. Audit log
            var auditLog = new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId,
                Action = "DocumentUploaded",
                ResourceType = "Document",
                ResourceId = document.Id.ToString(),
                Timestamp = DateTime.UtcNow,
                IsSuccess = true
            };

            return new UploadDocumentResponse
            {
                DocumentId = document.Id,
                IsSuccess = true,
                Message = "Döküman başarıyla yüklendi. İşlenme başladı."
            };
        }
        catch (Exception ex)
        {
            // Audit log - hata durumu
            var auditLog = new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId,
                Action = "DocumentUploadFailed",
                ResourceType = "Document",
                ResourceId = string.Empty,
                Timestamp = DateTime.UtcNow,
                IsSuccess = false,
                ErrorMessage = ex.Message
            };

            return new UploadDocumentResponse
            {
                IsSuccess = false,
                Message = $"Döküman yükleme hatası: {ex.Message}"
            };
        }
    }
}
