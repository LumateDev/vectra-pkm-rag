using System.ComponentModel.DataAnnotations;
using VectraPKM.Workspaces.Domain.Enums;

namespace VectraPKM.Workspaces.Api.Contracts;

/// <summary>Предоставление доступа к приватному документу по имени или email пользователя.</summary>
/// <param name="Login">Email или имя зарегистрированного пользователя.</param>
/// <param name="AccessLevel">Назначаемый уровень доступа.</param>
public sealed record InviteDocumentMemberRequest(
    [Required(ErrorMessage = "Укажите email или имя пользователя.")] string Login,
    [EnumDataType(typeof(DocumentAccessLevel))] DocumentAccessLevel AccessLevel);
