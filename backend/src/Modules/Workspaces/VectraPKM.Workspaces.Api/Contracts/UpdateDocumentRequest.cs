using System.ComponentModel.DataAnnotations;

namespace VectraPKM.Workspaces.Api.Contracts;

/// <summary>Новые заголовок и содержимое документа.</summary>
/// <param name="Title">Непустой заголовок.</param>
/// <param name="Markdown">Markdown-текст, в том числе пустой.</param>
public sealed record UpdateDocumentRequest(
    [Required(ErrorMessage = "Укажите заголовок документа.")] string Title,
    [Required(AllowEmptyStrings = true)] string Markdown);
