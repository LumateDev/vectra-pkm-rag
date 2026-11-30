namespace VectraPKM.Workspaces.Domain.Entities;

/// <summary>Участие пользователя в рабочем пространстве. Владелец хранится в Workspace.OwnerId.</summary>
public sealed class WorkspaceMember
{
    /// <summary>Идентификатор пространства.</summary>
    public Guid WorkspaceId { get; private set; }

    /// <summary>Идентификатор пользователя.</summary>
    public Guid UserId { get; private set; }

    /// <summary>Время присоединения в UTC.</summary>
    public DateTimeOffset JoinedAt { get; private set; }

    /// <summary>Создаёт запись об участии пользователя.</summary>
    /// <param name="workspaceId">Идентификатор пространства.</param>
    /// <param name="userId">Идентификатор участника.</param>
    /// <param name="joinedAt">Время присоединения.</param>
    public WorkspaceMember(Guid workspaceId, Guid userId, DateTimeOffset joinedAt)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(workspaceId, Guid.Empty);
        ArgumentOutOfRangeException.ThrowIfEqual(userId, Guid.Empty);

        WorkspaceId = workspaceId;
        UserId = userId;
        JoinedAt = joinedAt.ToUniversalTime();
    }
}
