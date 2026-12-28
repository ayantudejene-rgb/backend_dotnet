using AddisEats.Api.Data;
using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;

namespace AddisEats.Api.Services;

public class OrderService : IOrderService
{
    private readonly IRestaurantService _restaurants;

    public OrderService(IRestaurantService restaurants) => _restaurants = restaurants;

    public Result<Order> GetById(int id)
    {
        var order = InMemoryStore.Orders.FirstOrDefault(o => o.Id == id);
        if (order is null)
            return Result<Order>.Fail("ORDER_NOT_FOUND", "The requested order does not exist.", 404);

        return Result<Order>.Ok(order);
    }

    public Result<Order> Place(CreateOrderRequest req)
    {
        var restaurant = _restaurants.GetById(req.RestaurantId);
        if (restaurant is null)
            return Result<Order>.Fail("RESTAURANT_NOT_FOUND", "The requested restaurant does not exist.", 404);

        if (!restaurant.IsActive)
            return Result<Order>.Fail("RESTAURANT_CLOSED", "This restaurant is closed.", 409);

        decimal itemsTotal = 0m;
        int totalQty = 0;

        foreach (var line in req.Items)
        {
            if (line.Qty > 50)
                return Result<Order>.Fail("AMOUNT_INVALID", "Maximum 50 units per item is allowed.", 422);

            var menuItem = InMemoryStore.MenuItems
                .FirstOrDefault(m => m.Id == line.MenuItemId && m.RestaurantId == restaurant.Id);

            if (menuItem is null)
                return Result<Order>.Fail("MENU_ITEM_INVALID", "Menu item does not belong to this restaurant.", 422);

            itemsTotal += menuItem.PriceEtb * line.Qty;
            totalQty += line.Qty;
        }

        var total = itemsTotal + restaurant.DeliveryFeeEtb;

        if (total <= 0m)
            return Result<Order>.Fail("AMOUNT_INVALID", "Amount must be greater than zero ETB.", 422);

        var order = new Order
        {
            Id = InMemoryStore.NextOrderId(),
            RestaurantId = restaurant.Id,
            Area = req.Area,
            Qty = totalQty,
            TotalEtb = total,
            Status = OrderStatus.Placed
        };

        InMemoryStore.Orders.Add(order);
        return Result<Order>.Ok(order);
    }

    public Result<Order> UpdateStatus(int id, OrderStatus status)
    {
        var order = InMemoryStore.Orders.FirstOrDefault(o => o.Id == id);
        if (order is null)
            return Result<Order>.Fail("ORDER_NOT_FOUND", "The requested order does not exist.", 404);

        if (order.Status == OrderStatus.Delivered && status == OrderStatus.Cancelled)
            return Result<Order>.Fail("ORDER_ALREADY_DELIVERED", "A delivered order cannot be cancelled.", 409);

        order.Status = status;
        return Result<Order>.Ok(order);
    }

    public Result<Order> Cancel(int id)
    {
        var order = InMemoryStore.Orders.FirstOrDefault(o => o.Id == id);
        if (order is null)
            return Result<Order>.Fail("ORDER_NOT_FOUND", "The requested order does not exist.", 404);

        if (order.Status == OrderStatus.Delivered)
            return Result<Order>.Fail("ORDER_ALREADY_DELIVERED", "Cancelling a delivered order is not allowed.", 409);

        order.Status = OrderStatus.Cancelled;
        return Result<Order>.Ok(order);
    }
}