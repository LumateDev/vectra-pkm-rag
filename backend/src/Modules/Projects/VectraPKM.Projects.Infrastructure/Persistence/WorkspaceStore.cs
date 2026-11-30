using Microsoft.EntityFrameworkCore;
using VectraPKM.Projects.Application;
using VectraPKM.Projects.Domain.Entities;

namespace VectraPKM.Projects.Infrastructure.Persistence;

/// <summary>Хранилище рабочих пространств на основе EF Core.</summary>
internal sealed class WorkspaceStore(ProjectsDbContext db) : IWorkspaceStore
{
    /// <inheritdoc />
    public async Task AddAsync(Workspace workspace, CancellationToken cancellationToken)
    {
        db.Workspaces.Add(workspace);
        await db.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Workspace>> ListByUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await db.Workspaces.AsNoTracking()
            .Where(workspace => workspace.OwnerId == userId
                || db.WorkspaceMembers.Any(member =>
                    member.WorkspaceId == workspace.Id && member.UserId == userId))
            .OrderByDescending(workspace => workspace.CreatedAt)
            .ThenBy(workspace => workspace.Id)
            .ToListAsync(cancellationToken);
    }
}
