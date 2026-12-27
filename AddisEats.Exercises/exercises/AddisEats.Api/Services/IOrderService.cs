using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;

namespace AddisEats.Api.Services;

public interface IOrderService
{
    Order? GetById(int id);
    Order Create(CreateOrderRequest req);
    Order? UpdateStatus(int id, OrderStatus status);
}