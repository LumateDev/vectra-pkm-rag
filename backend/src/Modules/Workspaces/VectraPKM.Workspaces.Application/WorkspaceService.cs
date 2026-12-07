using VectraPKM.Workspaces.Domain.Entities;

namespace VectraPKM.Workspaces.Application;

/// <summary>Создание рабочих пространств и получение списка пространств пользователя.</summary>
public sealed class WorkspaceService(IWorkspaceStore store)
{
    /// <summary>Создаёт пространство, владельцем которого становится указанный пользователь.</summary>
    /// <param name="ownerId">Идентификатор владельца.</param>
    /// <param name="name">Название пространства.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Сохранённое пространство.</returns>
    public async Task<Workspace> CreateAsync(Guid ownerId, string name, CancellationToken cancellationToken)
    {
        var workspace = new Workspace(ownerId, name, DateTimeOffset.UtcNow);
        await store.AddAsync(workspace, cancellationToken);
        return workspace;
    }

    /// <summary>Возвращает пространства пользователя, включая приглашения в отдельные документы.</summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Пространства пользователя.</returns>
    public Task<IReadOnlyList<WorkspaceSummary>> ListAsync(Guid userId, CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(userId, Guid.Empty);
        return store.ListByUserAsync(userId, cancellationToken);
    }

    /// <summary>Переименовывает пространство, если текущий пользователь является владельцем.</summary>
    /// <param name="id">Идентификатор пространства.</param>
    /// <param name="ownerId">Идентификатор текущего пользователя.</param>
    /// <param name="name">Новое название.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Обновлённое пространство либо null при отсутствии доступа.</returns>
    public async Task<Workspace?> RenameAsync(Guid id, Guid ownerId, string name, CancellationToken cancellationToken)
    {
        var workspace = await store.FindByOwnerAsync(id, ownerId, cancellationToken);
        if (workspace is null) return null;

        workspace.Rename(name, DateTimeOffset.UtcNow);
        return await store.SaveNameAsync(workspace, cancellationToken) ? workspace : null;
    }
}
