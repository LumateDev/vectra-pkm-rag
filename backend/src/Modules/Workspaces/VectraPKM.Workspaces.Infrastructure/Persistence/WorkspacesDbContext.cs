using Microsoft.EntityFrameworkCore;
using VectraPKM.Workspaces.Domain.Entities;
using VectraPKM.Workspaces.Infrastructure.Persistence.Configurations;

namespace VectraPKM.Workspaces.Infrastructure.Persistence;

/// <summary>Контекст рабочих пространств, документов и участников.</summary>
public sealed class WorkspacesDbContext(DbContextOptions<WorkspacesDbContext> options) : DbContext(options)
{
    /// <summary>Рабочие пространства пользователей.</summary>
    public DbSet<Workspace> Workspaces => Set<Workspace>();

    /// <summary>Участники рабочих пространств.</summary>
    public DbSet<WorkspaceMember> WorkspaceMembers => Set<WorkspaceMember>();

    /// <summary>Корневые и вложенные документы.</summary>
    public DbSet<Document> Documents => Set<Document>();

    /// <summary>Пользователи с явно предоставленным доступом к документам.</summary>
    public DbSet<DocumentMember> DocumentMembers => Set<DocumentMember>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder builder)
    {
        var owner = builder.Entity<WorkspaceUser>();
        owner.ToTable("AspNetUsers", table => table.ExcludeFromMigrations());
        owner.HasKey(user => user.Id);

        builder.ApplyConfiguration(new WorkspaceConfiguration());
        builder.ApplyConfiguration(new WorkspaceMemberConfiguration());
        builder.ApplyConfiguration(new DocumentConfiguration());
        builder.ApplyConfiguration(new DocumentMemberConfiguration());
    }
}
