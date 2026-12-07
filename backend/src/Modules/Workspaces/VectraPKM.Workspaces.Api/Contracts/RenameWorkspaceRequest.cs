using System.ComponentModel.DataAnnotations;

namespace VectraPKM.Workspaces.Api.Contracts;

/// <summary>Новое название рабочего пространства.</summary>
/// <param name="Name">Непустое название.</param>
public sealed record RenameWorkspaceRequest(
    [Required(ErrorMessage = "Укажите название пространства.")] string Name);
