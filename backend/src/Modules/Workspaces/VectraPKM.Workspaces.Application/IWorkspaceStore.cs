using VectraPKM.Workspaces.Domain.Entities;

namespace VectraPKM.Workspaces.Application;

/// <summary>Хранилище рабочих пространств и их участников.</summary>
public interface IWorkspaceStore
{
    /// <summary>Сохраняет новое пространство с указанным в нём владельцем.</summary>
    /// <param name="workspace">Созданное пространство.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    Task AddAsync(Workspace workspace, CancellationToken cancellationToken);

    /// <summary>Возвращает пространства владельца, участника или приглашённого в документ гостя.</summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    Task<IReadOnlyList<WorkspaceSummary>> ListByUserAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>Возвращает пространство, только если пользователь является владельцем.</summary>
    Task<Workspace?> FindByOwnerAsync(Guid id, Guid ownerId, CancellationToken cancellationToken);

    /// <summary>Сохраняет название и время изменения с повторной проверкой владельца.</summary>
    Task<bool> SaveNameAsync(Workspace workspace, CancellationToken cancellationToken);
}
