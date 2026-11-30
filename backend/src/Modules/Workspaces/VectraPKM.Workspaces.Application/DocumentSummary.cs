using VectraPKM.Workspaces.Domain.Enums;

namespace VectraPKM.Workspaces.Application;

/// <summary>Документ без содержимого с эффективным доступом текущего пользователя.</summary>
public sealed record DocumentSummary(
    Guid Id, Guid WorkspaceId, Guid CreatorId, Guid? ParentDocumentId, Guid RootDocumentId,
    string Title, DocumentVisibility Visibility, DocumentAccessLevel AccessLevel,
    DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);
