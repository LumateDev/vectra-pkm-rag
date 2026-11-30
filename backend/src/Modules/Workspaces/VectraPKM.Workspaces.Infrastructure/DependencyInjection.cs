using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VectraPKM.Workspaces.Application;
using VectraPKM.Workspaces.Infrastructure.Persistence;

namespace VectraPKM.Workspaces.Infrastructure;

/// <summary>Регистрация контекста рабочих пространств.</summary>
public static class DependencyInjection
{
    /// <summary>Регистрирует WorkspacesDbContext в той же базе PostgreSQL, что и Auth.</summary>
    /// <param name="services">Коллекция сервисов приложения.</param>
    /// <param name="configuration">Конфигурация со строкой подключения ConnectionStrings:Auth.</param>
    /// <returns>Коллекция сервисов приложения.</returns>
    public static IServiceCollection AddWorkspacesInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Auth");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Не задана строка подключения ConnectionStrings:Auth.");

        services.AddDbContext<WorkspacesDbContext>(options =>
            options.UseNpgsql(connectionString,
                postgres => postgres.MigrationsHistoryTable("__ProjectsMigrationsHistory")));
        services.AddScoped<IDocumentStore, DocumentStore>();
        services.AddScoped<IWorkspaceStore, WorkspaceStore>();
        return services;
    }
}
