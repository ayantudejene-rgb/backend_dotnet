using AddisEats.Api.Data;
using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;

namespace AddisEats.Api.Services;

public class OrderService : IOrderService
{
    private readonly IRestaurantService _restaurants;

    public OrderService(IRestaurantService restaurants) => _restaurants = restaurants;

    public Order? GetById(int id) =>
        InMemoryStore.Orders.FirstOrDefault(o => o.Id == id);

    public Order Create(CreateOrderRequest req)
    {
        if (req.Qty <= 0)
            throw new ArgumentException("Qty must be positive.", nameof(req.Qty));

        var restaurant = _restaurants.GetById(req.RestaurantId)
            ?? throw new ArgumentException("Restaurant does not exist.", nameof(req.RestaurantId));

        var order = new Order
        {
            Id = InMemoryStore.NextOrderId(),
            RestaurantId = restaurant.Id,
            Area = req.Area,
            Qty = req.Qty,
            TotalEtb = restaurant.DeliveryFeeEtb * req.Qty,
            Status = OrderStatus.Placed
        };

        InMemoryStore.Orders.Add(order);
        return order;
    }

    public Order? UpdateStatus(int id, OrderStatus status)
    {
        var order = InMemoryStore.Orders.FirstOrDefault(o => o.Id == id);
        if (order is null) return null;

        order.Status = status;
        return order;
    }
}