namespace VectraPKM.Workspaces.Domain.Entities;

/// <summary>Рабочее пространство с владельцем, участниками и документами.</summary>
public sealed class Workspace
{
    /// <summary>Идентификатор рабочего пространства.</summary>
    public Guid Id { get; private set; }

    /// <summary>Идентификатор владельца. Владение не даёт доступа к чужим приватным документам.</summary>
    public Guid OwnerId { get; private set; }

    /// <summary>Название пространства.</summary>
    public string Name { get; private set; }

    /// <summary>Время создания в UTC.</summary>
    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>Время последнего изменения в UTC.</summary>
    public DateTimeOffset UpdatedAt { get; private set; }

    /// <summary>Создаёт рабочее пространство.</summary>
    /// <param name="ownerId">Идентификатор владельца.</param>
    /// <param name="name">Название пространства.</param>
    /// <param name="createdAt">Время создания.</param>
    public Workspace(Guid ownerId, string name, DateTimeOffset createdAt)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(ownerId, Guid.Empty);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Id = Guid.NewGuid();
        OwnerId = ownerId;
        Name = name.Trim();
        CreatedAt = createdAt.ToUniversalTime();
        UpdatedAt = CreatedAt;
    }

    /// <summary>Переименовывает пространство и обновляет время изменения.</summary>
    /// <param name="name">Новое непустое название.</param>
    /// <param name="updatedAt">Время изменения.</param>
    public void Rename(string name, DateTimeOffset updatedAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
        UpdatedAt = updatedAt.ToUniversalTime();
    }
}
