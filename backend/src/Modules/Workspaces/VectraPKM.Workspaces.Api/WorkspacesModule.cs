using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VectraPKM.Workspaces.Api.Controllers;
using VectraPKM.Workspaces.Application;
using VectraPKM.Workspaces.Infrastructure;

namespace VectraPKM.Workspaces.Api;

/// <summary>Точка подключения модуля Workspaces к приложению.</summary>
public static class WorkspacesModule
{
    /// <summary>Регистрирует сценарии, хранилище и контроллеры модуля.</summary>
    public static IServiceCollection AddWorkspacesModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddWorkspacesInfrastructure(configuration);
        services.AddScoped<DocumentService>();
        services.AddScoped<WorkspaceService>();
        services.AddControllers().AddApplicationPart(typeof(WorkspacesController).Assembly);
        return services;
    }
}
