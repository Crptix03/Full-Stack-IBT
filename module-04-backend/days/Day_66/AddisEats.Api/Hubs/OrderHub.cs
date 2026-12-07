using Microsoft.AspNetCore.SignalR;

namespace AddisEats.Api.Hubs;

public class OrderHub : Hub
{
    public async Task Watch(int orderId)
    {
        var groupName = $"order-{orderId}";

        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
    }
}