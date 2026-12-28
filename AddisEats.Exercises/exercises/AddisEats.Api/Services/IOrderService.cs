using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;

namespace AddisEats.Api.Services;

public interface IOrderService
{
    Result<Order> GetById(int id);
    Result<Order> Place(CreateOrderRequest req);
    Result<Order> UpdateStatus(int id, OrderStatus status);
    Result<Order> Cancel(int id);
}