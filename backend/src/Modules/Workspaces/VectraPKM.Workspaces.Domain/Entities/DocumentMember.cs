using VectraPKM.Workspaces.Domain.Enums;

namespace VectraPKM.Workspaces.Domain.Entities;

/// <summary>Приглашение пользователя в корневой приватный документ. Доступ распространяется на потомков.</summary>
public sealed class DocumentMember
{
    /// <summary>Идентификатор корневого приватного документа.</summary>
    public Guid DocumentId { get; private set; }

    /// <summary>Идентификатор приглашённого пользователя, включая гостей пространства.</summary>
    public Guid UserId { get; private set; }

    /// <summary>Назначенный уровень доступа.</summary>
    public DocumentAccessLevel AccessLevel { get; private set; }

    /// <summary>Время предоставления доступа в UTC.</summary>
    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>Создаёт запись о предоставлении доступа зарегистрированному пользователю.</summary>
    /// <param name="documentId">Идентификатор корневого приватного документа.</param>
    /// <param name="userId">Идентификатор пользователя, найденного по email или username.</param>
    /// <param name="accessLevel">Назначенный уровень доступа.</param>
    /// <param name="createdAt">Время предоставления доступа.</param>
    public DocumentMember(Guid documentId, Guid userId, DocumentAccessLevel accessLevel, DateTimeOffset createdAt)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(documentId, Guid.Empty);
        ArgumentOutOfRangeException.ThrowIfEqual(userId, Guid.Empty);
        if (!Enum.IsDefined(accessLevel))
            throw new ArgumentOutOfRangeException(nameof(accessLevel));

        DocumentId = documentId;
        UserId = userId;
        AccessLevel = accessLevel;
        CreatedAt = createdAt.ToUniversalTime();
    }
}
