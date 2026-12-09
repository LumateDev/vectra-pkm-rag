using VectraPKM.Workspaces.Domain.Entities;
using VectraPKM.Workspaces.Domain.Enums;

namespace VectraPKM.Workspaces.Application;

/// <summary>Создание, просмотр, редактирование и предоставление доступа к документам.</summary>
public sealed class DocumentService(IDocumentStore store)
{
    /// <summary>Возвращает доступные документы, включая приглашения вне пространства.</summary>
    public Task<IReadOnlyList<DocumentSummary>> ListAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken)
        => store.ListAsync(workspaceId, userId, cancellationToken);

    /// <summary>Открывает документ с учётом доступа ко всей ветке.</summary>
    public Task<DocumentAccess?> GetAsync(Guid id, Guid userId, CancellationToken cancellationToken)
        => store.FindAsync(id, userId, cancellationToken);

    /// <summary>Создаёт корневой документ участника пространства или дочерний документ доступной ветки.</summary>
    public async Task<DocumentAccess?> CreateAsync(Guid workspaceId, Guid userId, Guid? parentDocumentId,
        DocumentVisibility? visibility, string title, string markdown, CancellationToken cancellationToken)
    {
        DocumentSummary? parent = null;
        if (parentDocumentId.HasValue)
        {
            parent = (await store.FindAsync(parentDocumentId.Value, userId, cancellationToken))?.Summary;
            if (parent is null || parent.WorkspaceId != workspaceId || parent.AccessLevel < DocumentAccessLevel.CanEdit)
                return null;
        }
        else if (!await store.IsWorkspaceMemberAsync(workspaceId, userId, cancellationToken))
            return null;

        var document = new Document(workspaceId, userId, parentDocumentId, visibility, title, markdown, DateTimeOffset.UtcNow);
        await store.AddAsync(document, cancellationToken);
        var summary = new DocumentSummary(document.Id, workspaceId, userId, parentDocumentId,
            parent?.RootDocumentId ?? document.Id, document.Title,
            parent?.Visibility ?? document.Visibility!.Value, parent?.AccessLevel ?? DocumentAccessLevel.FullAccess,
            document.CreatedAt, document.UpdatedAt);
        return new DocumentAccess(document, summary);
    }

    /// <summary>Обновляет документ при наличии права редактирования.</summary>
    public async Task<DocumentAccess?> UpdateAsync(Guid id, Guid userId, string title, string markdown, CancellationToken cancellationToken)
    {
        var access = await store.FindAsync(id, userId, cancellationToken);
        if (access is null || access.Summary.AccessLevel < DocumentAccessLevel.CanEdit)
            return null;

        access.Document.Update(title, markdown, DateTimeOffset.UtcNow);
        await store.SaveAsync(access.Document, cancellationToken);
        return access with { Summary = access.Summary with { Title = access.Document.Title, UpdatedAt = access.Document.UpdatedAt } };
    }

    /// <summary>Переименовывает документ при наличии права редактирования.</summary>
    public async Task<DocumentSummary?> RenameAsync(Guid id, Guid userId, string title, CancellationToken cancellationToken)
    {
        var access = await store.FindAsync(id, userId, cancellationToken);
        if (access is null || access.Summary.AccessLevel < DocumentAccessLevel.CanEdit)
            return null;

        access.Document.Rename(title, DateTimeOffset.UtcNow);
        if (!await store.SaveTitleAsync(access.Document, cancellationToken)) return null;
        return access.Summary with { Title = access.Document.Title, UpdatedAt = access.Document.UpdatedAt };
    }

    /// <summary>Приглашает пользователя в приватную ветку с указанным уровнем доступа.</summary>
    /// <returns>Результат проверки документа, полномочий и существования приглашённого пользователя.</returns>
    public async Task<DocumentInvitationResult> InviteAsync(Guid id, Guid userId, string login,
        DocumentAccessLevel accessLevel, CancellationToken cancellationToken)
    {
        var access = await store.FindAsync(id, userId, cancellationToken);
        if (access is null || access.Summary.AccessLevel != DocumentAccessLevel.FullAccess)
            return DocumentInvitationResult.DocumentUnavailable;
        if (access.Summary.Visibility != DocumentVisibility.Private)
            return DocumentInvitationResult.PublicDocument;

        var invitedId = await store.FindUserAsync(login, cancellationToken);
        if (invitedId is null)
            return DocumentInvitationResult.UserNotFound;

        var root = await store.FindAsync(access.Summary.RootDocumentId, userId, cancellationToken);
        if (root is null)
            return DocumentInvitationResult.DocumentUnavailable;
        if (root.Document.CreatorId == invitedId)
            return DocumentInvitationResult.CreatorAlreadyHasAccess;

        await store.GrantAsync(access.Summary.RootDocumentId, invitedId.Value, accessLevel, cancellationToken);
        return DocumentInvitationResult.Success;
    }
}

/// <summary>Результат предоставления доступа к приватному документу.</summary>
public enum DocumentInvitationResult
{
    /// <summary>Доступ предоставлен.</summary>
    Success,
    /// <summary>Документ недоступен для управления.</summary>
    DocumentUnavailable,
    /// <summary>Документ уже доступен всем участникам пространства.</summary>
    PublicDocument,
    /// <summary>Приглашённый пользователь не найден.</summary>
    UserNotFound,
    /// <summary>Создатель уже имеет полный доступ.</summary>
    CreatorAlreadyHasAccess
}
