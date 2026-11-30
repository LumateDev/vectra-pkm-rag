namespace VectraPKM.Workspaces.Domain.Enums;

/// <summary>Уровень доступа приглашённого пользователя к документу и его потомкам.</summary>
public enum DocumentAccessLevel
{
    /// <summary>Просмотр документа.</summary>
    CanView = 0,

    /// <summary>Просмотр и комментирование.</summary>
    CanComment = 1,

    /// <summary>Просмотр, комментирование и редактирование.</summary>
    CanEdit = 2,

    /// <summary>Просмотр, комментирование, редактирование и управление доступом.</summary>
    FullAccess = 3
}
