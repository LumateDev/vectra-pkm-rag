namespace VectraPKM.Workspaces.Api.Contracts;

/// <summary>Данные рабочего пространства, доступного пользователю.</summary>
/// <param name="Id">Идентификатор пространства.</param>
/// <param name="OwnerId">Идентификатор владельца.</param>
/// <param name="Name">Название пространства.</param>
/// <param name="Role">Роль текущего пользователя.</param>
/// <param name="CreatedAt">Время создания в UTC.</param>
/// <param name="UpdatedAt">Время последнего изменения в UTC.</param>
public sealed record WorkspaceResponse(
    Guid Id, Guid OwnerId, string Name, string Role, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);
