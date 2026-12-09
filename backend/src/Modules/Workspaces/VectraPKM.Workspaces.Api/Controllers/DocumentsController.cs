using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VectraPKM.Workspaces.Api.Contracts;
using VectraPKM.Workspaces.Api.Extensions;
using VectraPKM.Workspaces.Application;
using VectraPKM.Shared.Api.Contracts;

namespace VectraPKM.Workspaces.Api.Controllers;

/// <summary>Документы рабочих пространств с наследованием доступа внутри ветки.</summary>
[ApiController]
[Authorize]
[Route("api/workspaces/{workspaceId:guid}/documents")]
public sealed class DocumentsController(DocumentService service) : ControllerBase
{
    /// <summary>Возвращает доступные документы для построения дерева любой глубины.</summary>
    [HttpGet(Name = "listDocuments")]
    [ProducesResponseType<ApiResult<IReadOnlyList<DocumentSummary>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResult<object>>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResult<IReadOnlyList<DocumentSummary>>>> List(
        Guid workspaceId, CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId)) return Challenge();
        var documents = await service.ListAsync(workspaceId, userId, cancellationToken);
        return Ok(new ApiResult<IReadOnlyList<DocumentSummary>>(documents));
    }

    /// <summary>Создаёт документ в пространстве или доступной для редактирования ветке.</summary>
    [HttpPost(Name = "createDocument")]
    [ProducesResponseType<ApiResult<DocumentResponse>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResult<object>>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiResult<object>>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiResult<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResult<DocumentResponse>>> Create(
        Guid workspaceId, CreateDocumentRequest request, CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId)) return Challenge();
        var access = await service.CreateAsync(workspaceId, userId, request.ParentDocumentId,
            request.Visibility, request.Title, request.Markdown, cancellationToken);
        if (access is null) return NotFound(new ApiResult<object>(error: "Пространство или родительский документ недоступен."));
        return CreatedAtRoute("getDocument", new { id = access.Document.Id },
            new ApiResult<DocumentResponse>(ToResponse(access)));
    }

    /// <summary>Открывает документ при наличии доступа к его корневому документу.</summary>
    [HttpGet("/api/documents/{id:guid}", Name = "getDocument")]
    [ProducesResponseType<ApiResult<DocumentResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResult<object>>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiResult<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResult<DocumentResponse>>> Get(Guid id, CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId)) return Challenge();
        var access = await service.GetAsync(id, userId, cancellationToken);
        return access is null ? NotFound(new ApiResult<object>(error: "Документ не найден.")) :
            Ok(new ApiResult<DocumentResponse>(ToResponse(access)));
    }

    /// <summary>Сохраняет документ при наличии права редактирования.</summary>
    [HttpPut("/api/documents/{id:guid}", Name = "updateDocument")]
    [ProducesResponseType<ApiResult<DocumentResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResult<object>>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiResult<object>>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiResult<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResult<DocumentResponse>>> Update(
        Guid id, UpdateDocumentRequest request, CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId)) return Challenge();
        var access = await service.UpdateAsync(id, userId, request.Title, request.Markdown, cancellationToken);
        return access is null ? NotFound(new ApiResult<object>(error: "Документ недоступен для редактирования.")) :
            Ok(new ApiResult<DocumentResponse>(ToResponse(access)));
    }

    /// <summary>Меняет название документа при наличии права редактирования.</summary>
    [HttpPatch("/api/documents/{id:guid}/title", Name = "renameDocument")]
    [ProducesResponseType<ApiResult<DocumentSummary>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResult<object>>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiResult<object>>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiResult<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResult<DocumentSummary>>> Rename(
        Guid id, RenameDocumentRequest request, CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId)) return Challenge();
        var document = await service.RenameAsync(id, userId, request.Title, cancellationToken);
        return document is null ? NotFound(new ApiResult<object>(error: "Документ недоступен для редактирования.")) :
            Ok(new ApiResult<DocumentSummary>(document));
    }

    /// <summary>Приглашает пользователя по email или username с заданным уровнем доступа к ветке.</summary>
    [HttpPost("/api/documents/{id:guid}/members", Name = "inviteDocumentMember")]
    [ProducesResponseType<ApiResult<bool>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResult<object>>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiResult<object>>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiResult<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResult<bool>>> Invite(
        Guid id, InviteDocumentMemberRequest request, CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId)) return Challenge();
        var result = await service.InviteAsync(id, userId, request.Login, request.AccessLevel, cancellationToken);
        return result switch
        {
            DocumentInvitationResult.Success => Ok(new ApiResult<bool>(true)),
            DocumentInvitationResult.DocumentUnavailable => NotFound(new ApiResult<object>(error: "Документ недоступен для управления.")),
            DocumentInvitationResult.UserNotFound => NotFound(new ApiResult<object>(error: "Пользователь не найден.")),
            DocumentInvitationResult.CreatorAlreadyHasAccess => BadRequest(new ApiResult<object>(error: "Создатель уже имеет полный доступ.")),
            _ => BadRequest(new ApiResult<object>(error: "Приглашения доступны для приватных документов."))
        };
    }

    private static DocumentResponse ToResponse(DocumentAccess access)
        => new(access.Summary, access.Document.Markdown);
}
