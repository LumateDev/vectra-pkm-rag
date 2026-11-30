using VectraPKM.Projects.Domain.Entities;

namespace VectraPKM.Projects.Application;

/// <summary>Хранилище рабочих пространств и их участников.</summary>
public interface IWorkspaceStore
{
    /// <summary>Сохраняет новое пространство с указанным в нём владельцем.</summary>
    /// <param name="workspace">Созданное пространство.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    Task AddAsync(Workspace workspace, CancellationToken cancellationToken);

    /// <summary>Возвращает пространства, где пользователь является владельцем или участником.</summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    Task<IReadOnlyList<Workspace>> ListByUserAsync(Guid userId, CancellationToken cancellationToken);
}
