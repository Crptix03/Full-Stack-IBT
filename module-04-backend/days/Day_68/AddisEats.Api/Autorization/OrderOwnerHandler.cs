using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using AddisEats.Api.Models;

namespace AddisEats.Api.Authorization;

public class OrderOwnerHandler : AuthorizationHandler<OperationAuthorizationRequirement, Order>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, OperationAuthorizationRequirement requirement, Order order)
    {
        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (context.User.IsInRole("Customer") && int.TryParse(userId, out var customerId) && order.CustomerId == customerId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}