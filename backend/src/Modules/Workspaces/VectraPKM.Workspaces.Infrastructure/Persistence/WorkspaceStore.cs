using Microsoft.EntityFrameworkCore;
using VectraPKM.Workspaces.Application;
using VectraPKM.Workspaces.Domain.Entities;

namespace VectraPKM.Workspaces.Infrastructure.Persistence;

/// <summary>Хранилище рабочих пространств на основе EF Core.</summary>
internal sealed class WorkspaceStore(WorkspacesDbContext db) : IWorkspaceStore
{
    /// <inheritdoc />
    public Task<Workspace?> FindByOwnerAsync(Guid id, Guid ownerId, CancellationToken cancellationToken)
        => db.Workspaces.AsNoTracking().SingleOrDefaultAsync(
            workspace => workspace.Id == id && workspace.OwnerId == ownerId, cancellationToken);

    /// <inheritdoc />
    public async Task<bool> SaveNameAsync(Workspace workspace, CancellationToken cancellationToken)
    {
        var updated = await db.Workspaces
            .Where(item => item.Id == workspace.Id && item.OwnerId == workspace.OwnerId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(item => item.Name, workspace.Name)
                .SetProperty(item => item.UpdatedAt, workspace.UpdatedAt), cancellationToken);
        return updated == 1;
    }

    /// <inheritdoc />
    public async Task AddAsync(Workspace workspace, CancellationToken cancellationToken)
    {
        db.Workspaces.Add(workspace);
        await db.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<WorkspaceSummary>> ListByUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await db.Workspaces.AsNoTracking()
            .Where(workspace => workspace.OwnerId == userId
                || db.WorkspaceMembers.Any(member =>
                    member.WorkspaceId == workspace.Id && member.UserId == userId)
                || db.DocumentMembers.Any(member => member.UserId == userId
                    && db.Documents.Any(document => document.Id == member.DocumentId && document.WorkspaceId == workspace.Id)))
            .OrderByDescending(workspace => workspace.CreatedAt)
            .ThenBy(workspace => workspace.Id)
            .Select(workspace => new WorkspaceSummary(workspace.Id, workspace.OwnerId, workspace.Name,
                workspace.OwnerId == userId ? "owner" : db.WorkspaceMembers.Any(member =>
                    member.WorkspaceId == workspace.Id && member.UserId == userId) ? "member" : "guest",
                workspace.CreatedAt, workspace.UpdatedAt))
            .ToListAsync(cancellationToken);
    }
}
