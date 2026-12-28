using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.Models.Dtos;

public class UpdateOrderStatusRequest
{
    [Required(ErrorMessage = "Status is required.")]
    [EnumDataType(typeof(OrderStatus), ErrorMessage = "Invalid order status.")]
    public OrderStatus Status { get; set; }
}