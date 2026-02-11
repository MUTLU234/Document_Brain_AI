using DocuBrainAI.Domain.Entities;

namespace DocuBrainAI.Application.Common.Interfaces;

/// <summary>
/// Veritabanı bağlamı interface'i
/// </summary>
public interface IApplicationDbContext
{
    IDbSet<Workspace> Workspaces { get; }
    IDbSet<Document> Documents { get; }
    IDbSet<ChatSession> ChatSessions { get; }
    IDbSet<ChatMessage> ChatMessages { get; }
    IDbSet<AuditLog> AuditLogs { get; }
    IDbSet<TokenUsage> TokenUsages { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

// IDbSet for interface
public interface IDbSet<T> where T : class
{
    IQueryable<T> AsQueryable();
}
