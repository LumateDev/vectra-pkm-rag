using Microsoft.EntityFrameworkCore;
using VectraPKM.Projects.Domain.Entities;
using VectraPKM.Projects.Infrastructure.Persistence.Configurations;

namespace VectraPKM.Projects.Infrastructure.Persistence;

/// <summary>Контекст данных модуля личных проектов.</summary>
public sealed class ProjectsDbContext(DbContextOptions<ProjectsDbContext> options) : DbContext(options)
{
    /// <summary>Личные проекты пользователей.</summary>
    public DbSet<Project> Projects => Set<Project>();

    /// <summary>Markdown-заметки в личных проектах.</summary>
    public DbSet<Note> Notes => Set<Note>();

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
        var owner = builder.Entity<ProjectOwner>();
        owner.ToTable("AspNetUsers", table => table.ExcludeFromMigrations());
        owner.HasKey(user => user.Id);

        builder.ApplyConfiguration(new ProjectConfiguration());
        builder.ApplyConfiguration(new NoteConfiguration());
        builder.ApplyConfiguration(new WorkspaceConfiguration());
        builder.ApplyConfiguration(new WorkspaceMemberConfiguration());
        builder.ApplyConfiguration(new DocumentConfiguration());
        builder.ApplyConfiguration(new DocumentMemberConfiguration());
    }
}
