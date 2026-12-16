using System.Security.Claims;
using Marketplace.Api.Contracts;
using Microsoft.AspNetCore.Authorization;

namespace Marketplace.Api.Security;

public sealed class ListingOwnerOrAdminHandler : AuthorizationHandler<ListingOwnerRequirement, ListingOwnership>
{
    public const string PolicyName = "ListingOwnerOrAdmin";

    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        ListingOwnerRequirement requirement,
        ListingOwnership resource)
    {
        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (context.User.IsInRole("Admin") || userId == resource.SellerId.ToString())
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
