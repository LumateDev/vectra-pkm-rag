using System.ComponentModel.DataAnnotations;

namespace VectraPKM.Workspaces.Api.Contracts;

/// <summary>Данные для создания рабочего пространства.</summary>
/// <param name="Name">Название пространства.</param>
public sealed record CreateWorkspaceRequest(
    [Required(ErrorMessage = "Укажите название пространства.")] string Name);
