namespace VectraPKM.Workspaces.Domain.Enums;

/// <summary>Видимость корневого документа и его дочерних документов.</summary>
public enum DocumentVisibility
{
    /// <summary>Доступен создателю и приглашённым пользователям.</summary>
    Private = 0,

    /// <summary>Доступен всем участникам рабочего пространства с полными правами.</summary>
    Public = 1
}
