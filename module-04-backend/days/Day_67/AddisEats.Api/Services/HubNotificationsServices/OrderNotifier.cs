using AddisEats.Api.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace AddisEats.Api.Services.HubNotificationsServices;

public class OrderNotifier 
{
	private readonly IHubContext<OrderHub> _hubContext;
	public OrderNotifier(IHubContext<OrderHub> hubContext)
	{
		_hubContext = hubContext;
	}
	public async Task StatusChangedAsync(int orderId, string Status)
	{
		var groupName = $"order-{orderId}";
		var update = new { OrderId = orderId, Status = Status };
		await _hubContext.Clients.Group(groupName).SendAsync("OrderStatusChanged", update);
	}
}