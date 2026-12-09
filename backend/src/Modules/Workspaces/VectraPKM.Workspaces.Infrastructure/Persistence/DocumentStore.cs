using Microsoft.EntityFrameworkCore;
using VectraPKM.Workspaces.Application;
using VectraPKM.Workspaces.Domain.Entities;
using VectraPKM.Workspaces.Domain.Enums;

namespace VectraPKM.Workspaces.Infrastructure.Persistence;

/// <summary>Документы PostgreSQL с рекурсивным наследованием разрешений от корня.</summary>
internal sealed class DocumentStore(WorkspacesDbContext db) : IDocumentStore
{
    public Task<bool> IsWorkspaceMemberAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken)
        => db.Workspaces.AnyAsync(workspace => workspace.Id == workspaceId &&
            (workspace.OwnerId == userId || db.WorkspaceMembers.Any(member =>
                member.WorkspaceId == workspaceId && member.UserId == userId)), cancellationToken);

    // CTE начинает обход только с доступных корней. Приватные документы других пользователей
    // не попадают в результат даже для владельца пространства. Потомки наследуют права корня.
    private IQueryable<DocumentSummary> AccessibleDocuments(Guid userId)
        => db.Database.SqlQuery<DocumentSummary>($"""
            WITH RECURSIVE accessible AS (
                SELECT d.*, d."Id" AS "RootDocumentId",
                    d."Visibility" AS "EffectiveVisibility",
                    CASE WHEN d."CreatorId" = {userId} THEN {(int)DocumentAccessLevel.FullAccess}
                         WHEN d."Visibility" = {(int)DocumentVisibility.Public}
                              AND (w."OwnerId" = {userId} OR wm."UserId" IS NOT NULL)
                              THEN {(int)DocumentAccessLevel.FullAccess}
                         ELSE dm."AccessLevel" END AS "AccessLevel"
                FROM "Documents" d
                JOIN "Workspaces" w ON w."Id" = d."WorkspaceId"
                LEFT JOIN "WorkspaceMembers" wm ON wm."WorkspaceId" = w."Id" AND wm."UserId" = {userId}
                LEFT JOIN "DocumentMembers" dm ON dm."DocumentId" = d."Id" AND dm."UserId" = {userId}
                WHERE d."ParentDocumentId" IS NULL
                  AND (d."CreatorId" = {userId}
                       OR (d."Visibility" = {(int)DocumentVisibility.Private} AND dm."UserId" IS NOT NULL)
                       OR (d."Visibility" = {(int)DocumentVisibility.Public}
                           AND (w."OwnerId" = {userId} OR wm."UserId" IS NOT NULL)))
                UNION ALL
                SELECT child.*, parent."RootDocumentId", parent."EffectiveVisibility", parent."AccessLevel"
                FROM "Documents" child
                JOIN accessible parent ON child."ParentDocumentId" = parent."Id"
                    AND child."WorkspaceId" = parent."WorkspaceId"
            )
            SELECT "Id", "WorkspaceId", "CreatorId", "ParentDocumentId", "RootDocumentId", "Title",
                "EffectiveVisibility" AS "Visibility", "AccessLevel", "CreatedAt", "UpdatedAt"
            FROM accessible
            """);

    public async Task<IReadOnlyList<DocumentSummary>> ListAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken)
        => await AccessibleDocuments(userId).Where(document => document.WorkspaceId == workspaceId)
            .OrderBy(document => document.CreatedAt).ThenBy(document => document.Id).ToListAsync(cancellationToken);

    public async Task<DocumentAccess?> FindAsync(Guid id, Guid userId, CancellationToken cancellationToken)
    {
        var summary = await AccessibleDocuments(userId).SingleOrDefaultAsync(document => document.Id == id, cancellationToken);
        if (summary is null) return null;
        var document = await db.Documents.AsNoTracking().SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        return document is null ? null : new DocumentAccess(document, summary);
    }

    public async Task AddAsync(Document document, CancellationToken cancellationToken)
    {
        db.Documents.Add(document);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task SaveAsync(Document document, CancellationToken cancellationToken)
        => await db.Documents.Where(item => item.Id == document.Id).ExecuteUpdateAsync(setters => setters
            .SetProperty(item => item.Title, document.Title)
            .SetProperty(item => item.Markdown, document.Markdown)
            .SetProperty(item => item.UpdatedAt, document.UpdatedAt), cancellationToken);

    public async Task<bool> SaveTitleAsync(Document document, CancellationToken cancellationToken)
        => await db.Documents.Where(item => item.Id == document.Id).ExecuteUpdateAsync(setters => setters
            .SetProperty(item => item.Title, document.Title)
            .SetProperty(item => item.UpdatedAt, document.UpdatedAt), cancellationToken) == 1;

    public Task<Guid?> FindUserAsync(string login, CancellationToken cancellationToken)
    {
        var normalized = login.Trim().Normalize().ToUpperInvariant();
        return db.Set<WorkspaceUser>().Where(user => login.Contains('@')
                ? user.NormalizedEmail == normalized : user.NormalizedUserName == normalized)
            .Select(user => (Guid?)user.Id).SingleOrDefaultAsync(cancellationToken);
    }

    public async Task GrantAsync(Guid documentId, Guid userId, DocumentAccessLevel accessLevel, CancellationToken cancellationToken)
        => await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO "DocumentMembers" ("DocumentId", "UserId", "AccessLevel", "CreatedAt")
            VALUES ({documentId}, {userId}, {(int)accessLevel}, {DateTimeOffset.UtcNow})
            ON CONFLICT ("DocumentId", "UserId") DO UPDATE SET "AccessLevel" = EXCLUDED."AccessLevel"
            """, cancellationToken);
}
