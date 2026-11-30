using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VectraPKM.Workspaces.Api.Contracts;
using VectraPKM.Workspaces.Api.Extensions;
using VectraPKM.Workspaces.Application;
using VectraPKM.Workspaces.Domain.Entities;
using VectraPKM.Shared.Api.Contracts;

namespace VectraPKM.Workspaces.Api.Controllers;

/// <summary>Создание и получение рабочих пространств текущего пользователя.</summary>
[ApiController]
[Authorize]
[Route("api/workspaces")]
public sealed class WorkspacesController(WorkspaceService workspaceService) : ControllerBase
{
    /// <summary>Создаёт пространство с текущим пользователем в качестве владельца.</summary>
    /// <param name="request">Название создаваемого пространства.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpPost(Name = "createWorkspace")]
    [ProducesResponseType<ApiResult<WorkspaceResponse>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResult<object>>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiResult<object>>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResult<WorkspaceResponse>>> Create(
        [FromBody] CreateWorkspaceRequest request,
        CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId))
            return Challenge();

        var workspace = await workspaceService.CreateAsync(userId, request.Name, cancellationToken);
        var response = new WorkspaceResponse(
            workspace.Id, workspace.OwnerId, workspace.Name, "owner", workspace.CreatedAt, workspace.UpdatedAt);
        return StatusCode(StatusCodes.Status201Created, new ApiResult<WorkspaceResponse>(response));
    }

    /// <summary>Возвращает пространства пользователя, включая гостевой доступ к отдельным документам.</summary>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpGet(Name = "listWorkspaces")]
    [ProducesResponseType<ApiResult<IReadOnlyList<WorkspaceResponse>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResult<object>>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResult<IReadOnlyList<WorkspaceResponse>>>> List(
        CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId))
            return Challenge();

        var workspaces = await workspaceService.ListAsync(userId, cancellationToken);
        return Ok(new ApiResult<IReadOnlyList<WorkspaceResponse>>(workspaces.Select(ToResponse).ToArray()));
    }

    private static WorkspaceResponse ToResponse(WorkspaceSummary workspace)
        => new(workspace.Id, workspace.OwnerId, workspace.Name, workspace.Role, workspace.CreatedAt, workspace.UpdatedAt);
}
