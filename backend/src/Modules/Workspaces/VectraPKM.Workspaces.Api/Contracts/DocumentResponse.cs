using VectraPKM.Workspaces.Application;

namespace VectraPKM.Workspaces.Api.Contracts;

/// <summary>Метаданные, эффективные разрешения и содержимое открытого документа.</summary>
/// <param name="Details">Метаданные и доступ текущего пользователя.</param>
/// <param name="Markdown">Исходный текст документа.</param>
public sealed record DocumentResponse(DocumentSummary Details, string Markdown);
