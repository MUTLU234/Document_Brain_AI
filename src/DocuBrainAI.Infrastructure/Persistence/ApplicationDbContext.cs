using Microsoft.EntityFrameworkCore;
using DocuBrainAI.Domain.Entities;
using DocuBrainAI.Application.Common.Interfaces;

namespace DocuBrainAI.Infrastructure.Persistence;

/// <summary>
/// PostgreSQL veritabanı bağlamı
/// </summary>
public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Workspace> WorkspacesSet => Set<Workspace>();
    public DbSet<Document> DocumentsSet => Set<Document>();
    public DbSet<ChatSession> ChatSessionsSet => Set<ChatSession>();
    public DbSet<ChatMessage> ChatMessagesSet => Set<ChatMessage>();
    public DbSet<AuditLog> AuditLogsSet => Set<AuditLog>();
    public DbSet<TokenUsage> TokenUsagesSet => Set<TokenUsage>();

    // Interface implementation with wrapper
    IDbSet<Workspace> IApplicationDbContext.Workspaces => new DbSetWrapper<Workspace>(WorkspacesSet);
    IDbSet<Document> IApplicationDbContext.Documents => new DbSetWrapper<Document>(DocumentsSet);
    IDbSet<ChatSession> IApplicationDbContext.ChatSessions => new DbSetWrapper<ChatSession>(ChatSessionsSet);
    IDbSet<ChatMessage> IApplicationDbContext.ChatMessages => new DbSetWrapper<ChatMessage>(ChatMessagesSet);
    IDbSet<AuditLog> IApplicationDbContext.AuditLogs => new DbSetWrapper<AuditLog>(AuditLogsSet);
    IDbSet<TokenUsage> IApplicationDbContext.TokenUsages => new DbSetWrapper<TokenUsage>(TokenUsagesSet);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuration'ları uygula
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // Soft delete global filter
        modelBuilder.Entity<Workspace>().HasQueryFilter(w => !w.IsDeleted);
        modelBuilder.Entity<Document>().HasQueryFilter(d => !d.IsDeleted);
        modelBuilder.Entity<ChatSession>().HasQueryFilter(s => !s.IsDeleted);
        modelBuilder.Entity<ChatMessage>().HasQueryFilter(m => !m.IsDeleted);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // UpdatedDate otomatik güncelleme
        foreach (var entry in ChangeTracker.Entries<Domain.Common.BaseEntity>())
        {
            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedDate = DateTime.UtcNow;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}

// DbSet wrapper implementation
public class DbSetWrapper<T> : IDbSet<T> where T : class
{
    private readonly DbSet<T> _dbSet;

    public DbSetWrapper(DbSet<T> dbSet)
    {
        _dbSet = dbSet;
    }

    public IQueryable<T> AsQueryable() => _dbSet.AsQueryable();
}
