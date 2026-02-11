using MediatR;
using Microsoft.AspNetCore.Mvc;
using DocuBrainAI.Application.Features.Documents.Commands.UploadDocument;
using DocuBrainAI.Application.Features.Documents.Queries.QueryDocument;

namespace DocuBrainAI.API.Controllers;

/// <summary>
/// Döküman yönetimi controller'ı
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class DocumentsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<DocumentsController> _logger;

    public DocumentsController(IMediator mediator, ILogger<DocumentsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// PDF döküman yükle
    /// </summary>
    /// <param name="workspaceId">Workspace ID</param>
    /// <param name="file">PDF dosyası</param>
    /// <param name="cancellationToken">İptal token'ı</param>
    /// <returns>Yüklenen döküman bilgisi</returns>
    [HttpPost("upload")]
    [ProducesResponseType(typeof(UploadDocumentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadDocument(
        [FromForm] Guid workspaceId,
        [FromForm] IFormFile file,
        CancellationToken cancellationToken)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { message = "Dosya yüklenmedi" });
            }

            if (!file.ContentType.Equals("application/pdf", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Sadece PDF dosyaları kabul edilir" });
            }

            // Kullanıcı ID'sini auth'dan al (şimdilik sabit)
            var userId = HttpContext.User.Identity?.Name ?? "anonymous";

            var command = new UploadDocumentCommand
            {
                WorkspaceId = workspaceId,
                FileName = file.FileName,
                FileStream = file.OpenReadStream(),
                ContentType = file.ContentType,
                FileSize = file.Length,
                UserId = userId
            };

            var result = await _mediator.Send(command, cancellationToken);

            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Döküman yükleme hatası");
            return StatusCode(500, new { message = "Sunucu hatası" });
        }
    }

    /// <summary>
    /// Döküman hakkında soru sor (RAG)
    /// </summary>
    /// <param name="id">Döküman ID</param>
    /// <param name="request">Soru isteği</param>
    /// <param name="cancellationToken">İptal token'ı</param>
    /// <returns>AI cevabı</returns>
    [HttpPost("{id}/query")]
    [ProducesResponseType(typeof(QueryDocumentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> QueryDocument(
        Guid id,
        [FromBody] QueryDocumentRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var userId = HttpContext.User.Identity?.Name ?? "anonymous";

            var query = new QueryDocumentQuery
            {
                DocumentId = id,
                Question = request.Question,
                SessionId = request.SessionId,
                UserId = userId,
                TopK = request.TopK ?? 5,
                UseHybridSearch = request.UseHybridSearch ?? true
            };

            var result = await _mediator.Send(query, cancellationToken);

            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Döküman sorgulama hatası");
            return StatusCode(500, new { message = "Sunucu hatası" });
        }
    }

    /// <summary>
    /// Döküman işlenme durumunu kontrol et
    /// </summary>
    /// <param name="id">Döküman ID</param>
    /// <returns>İşlenme durumu</returns>
    [HttpGet("{id}/status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDocumentStatus(Guid id)
    {
        // Bu endpoint için basit bir query handler oluşturulabilir
        // Şimdilik placeholder
        return Ok(new
        {
            documentId = id,
            isProcessed = true,
            message = "Döküman işleme tamamlandı"
        });
    }
}

/// <summary>
/// Soru isteği DTO
/// </summary>
public class QueryDocumentRequest
{
    public string Question { get; set; } = string.Empty;
    public Guid? SessionId { get; set; }
    public int? TopK { get; set; }
    public bool? UseHybridSearch { get; set; }
}
