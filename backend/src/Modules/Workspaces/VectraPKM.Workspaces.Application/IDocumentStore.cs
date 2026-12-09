using VectraPKM.Workspaces.Domain.Entities;
using VectraPKM.Workspaces.Domain.Enums;

namespace VectraPKM.Workspaces.Application;

/// <summary>Хранение документов и выборки с наследуемыми разрешениями пользователя.</summary>
public interface IDocumentStore
{
    /// <summary>Проверяет участие пользователя в пространстве, включая владение.</summary>
    Task<bool> IsWorkspaceMemberAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken);
    /// <summary>Возвращает только доступные пользователю документы пространства.</summary>
    Task<IReadOnlyList<DocumentSummary>> ListAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken);
    /// <summary>Возвращает содержимое и доступ либо null, если документ недоступен.</summary>
    Task<DocumentAccess?> FindAsync(Guid id, Guid userId, CancellationToken cancellationToken);
    /// <summary>Сохраняет новый документ.</summary>
    Task AddAsync(Document document, CancellationToken cancellationToken);
    /// <summary>Сохраняет заголовок и содержимое документа.</summary>
    Task SaveAsync(Document document, CancellationToken cancellationToken);
    /// <summary>Сохраняет только название и дату. Возвращает false, если документ удалён.</summary>
    Task<bool> SaveTitleAsync(Document document, CancellationToken cancellationToken);
    /// <summary>Находит зарегистрированного пользователя по email или имени.</summary>
    Task<Guid?> FindUserAsync(string login, CancellationToken cancellationToken);
    /// <summary>Предоставляет или обновляет доступ пользователя к корневому документу.</summary>
    Task GrantAsync(Guid documentId, Guid userId, DocumentAccessLevel accessLevel, CancellationToken cancellationToken);
}
