using System.ComponentModel.DataAnnotations;

namespace VectraPKM.Workspaces.Api.Contracts;

/// <summary>Новое название документа.</summary>
/// <param name="Title">Непустой заголовок.</param>
public sealed record RenameDocumentRequest(
    [Required(ErrorMessage = "Укажите заголовок документа.")] string Title);
