namespace VectraPKM.Workspaces.Infrastructure.Persistence;

/// <summary>Учётная запись Auth для внешних ключей и поиска приглашённых пользователей.</summary>
internal sealed class WorkspaceUser
{
    public Guid Id { get; private set; }
    public string? NormalizedEmail { get; private set; }
    public string? NormalizedUserName { get; private set; }
}
