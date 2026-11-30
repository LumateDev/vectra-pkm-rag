using VectraPKM.Workspaces.Domain.Entities;

namespace VectraPKM.Workspaces.Application;

/// <summary>Содержимое документа и вычисленные разрешения пользователя.</summary>
public sealed record DocumentAccess(Document Document, DocumentSummary Summary);
