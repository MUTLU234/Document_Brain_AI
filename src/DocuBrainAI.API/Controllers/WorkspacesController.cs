using Microsoft.AspNetCore.Mvc;

namespace DocuBrainAI.API.Controllers;

/// <summary>
/// Workspace yönetimi controller'ı
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class WorkspacesController : ControllerBase
{
    private readonly ILogger<WorkspacesController> _logger;

    public WorkspacesController(ILogger<WorkspacesController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Tüm workspace'leri listele
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetWorkspaces()
    {
        // Placeholder - GetWorkspacesQuery oluşturulabilir
        return Ok(new[]
        {
            new { id = Guid.NewGuid(), name = "My Workspace", description = "Default workspace" }
        });
    }

    /// <summary>
    /// Workspace oluştur
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateWorkspace([FromBody] CreateWorkspaceRequest request)
    {
        // Placeholder - CreateWorkspaceCommand oluşturulabilir
        var newId = Guid.NewGuid();
        return CreatedAtAction(nameof(GetWorkspace), new { id = newId }, new
        {
            id = newId,
            name = request.Name,
            description = request.Description
        });
    }

    /// <summary>
    /// Workspace detaylarını getir
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetWorkspace(Guid id)
    {
        // Placeholder
        return Ok(new { id, name = "My Workspace", description = "Default workspace" });
    }
}

public class CreateWorkspaceRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
