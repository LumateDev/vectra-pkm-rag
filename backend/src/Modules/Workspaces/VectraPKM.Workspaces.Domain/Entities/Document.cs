using VectraPKM.Workspaces.Domain.Enums;

namespace VectraPKM.Workspaces.Domain.Entities;

/// <summary>Документ рабочего пространства, который может содержать дочерние документы.</summary>
public sealed class Document
{
    /// <summary>Идентификатор документа.</summary>
    public Guid Id { get; private set; }

    /// <summary>Идентификатор рабочего пространства.</summary>
    public Guid WorkspaceId { get; private set; }

    /// <summary>Идентификатор создателя документа.</summary>
    public Guid CreatorId { get; private set; }

    /// <summary>Родительский документ в том же пространстве. У корневого документа отсутствует.</summary>
    public Guid? ParentDocumentId { get; private set; }

    /// <summary>Видимость корневого документа. У дочернего отсутствует, поскольку доступ наследуется.</summary>
    public DocumentVisibility? Visibility { get; private set; }

    /// <summary>Заголовок документа.</summary>
    public string Title { get; private set; }

    /// <summary>Исходный Markdown-текст.</summary>
    public string Markdown { get; private set; }

    /// <summary>Время создания в UTC.</summary>
    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>Время последнего изменения в UTC.</summary>
    public DateTimeOffset UpdatedAt { get; private set; }

    /// <summary>Создаёт корневой документ или дочерний документ с наследуемым доступом.</summary>
    /// <param name="workspaceId">Идентификатор пространства.</param>
    /// <param name="creatorId">Идентификатор создателя.</param>
    /// <param name="parentDocumentId">Родительский документ или null для корневого.</param>
    /// <param name="visibility">Видимость для корневого документа или null для дочернего.</param>
    /// <param name="title">Непустой заголовок.</param>
    /// <param name="markdown">Текст, в том числе пустой.</param>
    /// <param name="createdAt">Время создания.</param>
    public Document(
        Guid workspaceId,
        Guid creatorId,
        Guid? parentDocumentId,
        DocumentVisibility? visibility,
        string title,
        string markdown,
        DateTimeOffset createdAt)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(workspaceId, Guid.Empty);
        ArgumentOutOfRangeException.ThrowIfEqual(creatorId, Guid.Empty);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentNullException.ThrowIfNull(markdown);

        if (parentDocumentId == Guid.Empty)
            throw new ArgumentException("Идентификатор родителя не может быть пустым.", nameof(parentDocumentId));
        if (parentDocumentId.HasValue == visibility.HasValue)
            throw new ArgumentException("Видимость задаётся только корневому документу.", nameof(visibility));
        if (visibility.HasValue && !Enum.IsDefined(visibility.Value))
            throw new ArgumentOutOfRangeException(nameof(visibility));

        Id = Guid.NewGuid();
        WorkspaceId = workspaceId;
        CreatorId = creatorId;
        ParentDocumentId = parentDocumentId;
        Visibility = visibility;
        Title = title.Trim();
        Markdown = markdown;
        CreatedAt = createdAt.ToUniversalTime();
        UpdatedAt = CreatedAt;
    }
    /// <summary>Обновляет заголовок и текст документа.</summary>
    /// <param name="title">Новый заголовок.</param>
    /// <param name="markdown">Новый Markdown-текст.</param>
    /// <param name="updatedAt">Время изменения.</param>
    public void Update(string title, string markdown, DateTimeOffset updatedAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentNullException.ThrowIfNull(markdown);
        Title = title.Trim();
        Markdown = markdown;
        UpdatedAt = updatedAt.ToUniversalTime();
    }

    /// <summary>Меняет название документа и время изменения.</summary>
    /// <param name="title">Непустой заголовок.</param>
    /// <param name="updatedAt">Время изменения.</param>
    public void Rename(string title, DateTimeOffset updatedAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        Title = title.Trim();
        UpdatedAt = updatedAt.ToUniversalTime();
    }
}
