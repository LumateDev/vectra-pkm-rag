using System.Security.Claims;

namespace VectraPKM.Workspaces.Api.Extensions;

internal static class WorkspacePrincipalExtensions
{
    internal static bool TryGetUserId(this ClaimsPrincipal user, out Guid ownerId)
        => Guid.TryParse(user.FindFirstValue("sub"), out ownerId) && ownerId != Guid.Empty;
}
