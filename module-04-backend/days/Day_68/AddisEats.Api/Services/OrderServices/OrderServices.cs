using AddisEats.Api.Models;
using AddisEats.Api.DTOs;
using AddisEats.Api.Common;
using AddisEats.Api.Services.RestaurantServices;
using AddisEats.Api.Services.HubNotificationsServices;

namespace AddisEats.Api.Services.OrderServices;

public class OrderServices : IOrderService
{
    private static readonly List<Order> _orders = new List<Order>()
    {
        new Order
        {
            Id = 1,
            RestaurantId = 1,
            MenuItemId = 1,
            CustomerId = 1,
            DelivaryAddress = "Addis Ababa, Ethiopia",
            CustomerPhone = "0911234567",
            Quantity = 2,
            TotalAmount = 100.00m,
            Status = "Pending"
        },
        new Order
        {
            Id = 2,
            RestaurantId = 2,
            MenuItemId = 3,
            CustomerId = 2,
            DelivaryAddress = "Los Angeles, CA, USA",
            CustomerPhone = "555-123-4567",
            Quantity = 1,
            TotalAmount = 50.00m,
            Status = "Pending"
        },
        new Order
        {
            Id = 3,
            RestaurantId = 1,
            MenuItemId = 2,
            CustomerId = 3,
            DelivaryAddress = "New York, NY, USA",
            CustomerPhone = "555-987-6543",
            Quantity = 3,
            TotalAmount = 75.00m,
            Status = "Pending"
        }
    };

    private static int _nextId = 1;

    private readonly IRestaurantService _restaurantService;
    private readonly ILogger<OrderServices> _logger;
    private readonly OrderNotifier _notifier;

    public OrderServices(IRestaurantService restaurantService, ILogger<OrderServices> logger, OrderNotifier notifier)
    {
        _restaurantService = restaurantService;
        _logger = logger;
        _notifier = notifier;
    }

    public Order? GetById(int id)
    {
        var order = _orders.FirstOrDefault(o => o.Id == id);
        return order;
    }

    public Result<Order> CreateOrder(CreateOrderDTO createDTO, int customerId)
    {
        _logger.LogInformation("Placing order for restaurant {RestaruantId} in {DeliveryAddress}", createDTO.RestaurantId, createDTO.DelivaryAddress);

        var restaurant = _restaurantService.GetById(createDTO.RestaurantId);
        if(restaurant is null)
        {
            return Result<Order>.Fail("RESTAURANT_NOT_FOUND", "The selected restaurant does not exist.", 404);
        }

        if(!restaurant.IsActive)
        {
            return Result<Order>.Fail("RESTAURANT_NOT_ACTIVE", "The selected restaurant is not active.", 409);
        }

        Order o = new Order
        {
            Id = _nextId++,
            RestaurantId = createDTO.RestaurantId,
            MenuItemId = createDTO.MenuItemId,
            CustomerId = customerId,
            CoustomerName = createDTO.CoustomerName,
            DelivaryAddress = createDTO.DelivaryAddress,
            CustomerPhone = createDTO.CustomerPhone,
            Quantity = createDTO.Quantity,
            TotalAmount = createDTO.TotalAmount
        };

        _orders.Add(o);

        _logger.LogInformation("Order placed for restaurant {RestaruantId} in {DeliveryAddress}", createDTO.RestaurantId, createDTO.DelivaryAddress);

        return Result<Order>.Ok(o);

    }

    public async Task<Result<Order>> UpdateOrderStatus(int orderId, string newStatus)
    {
        var order = _orders.FirstOrDefault(o => o.Id == orderId);
        if (order == null)
        {
            return Result<Order>.Fail("ORDER_NOT_FOUND", "The specified order does not exist.", 404);
        }
        order.Status = newStatus;

        _notifier.StatusChangedAsync(orderId, newStatus);

        return Result<Order>.Ok(order);
    }
}   