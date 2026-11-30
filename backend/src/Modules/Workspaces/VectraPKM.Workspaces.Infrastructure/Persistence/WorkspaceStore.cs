using Microsoft.EntityFrameworkCore;
using VectraPKM.Workspaces.Application;
using VectraPKM.Workspaces.Domain.Entities;

namespace VectraPKM.Workspaces.Infrastructure.Persistence;

/// <summary>Хранилище рабочих пространств на основе EF Core.</summary>
internal sealed class WorkspaceStore(WorkspacesDbContext db) : IWorkspaceStore
{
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
