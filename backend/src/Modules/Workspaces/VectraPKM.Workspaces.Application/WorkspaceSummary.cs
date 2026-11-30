namespace VectraPKM.Workspaces.Application;

/// <summary>Рабочее пространство и роль текущего пользователя: owner, member или guest.</summary>
public sealed record WorkspaceSummary(Guid Id, Guid OwnerId, string Name,
    string Role, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);
