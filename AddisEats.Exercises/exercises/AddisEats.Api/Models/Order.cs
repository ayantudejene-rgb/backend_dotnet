namespace AddisEats.Api.Models;

public class Order
{
    public int Id { get; init; }
    public int RestaurantId { get; init; }
    public string Area { get; set; } = "";
    public int Qty { get; set; }
    public decimal TotalEtb { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Placed;
    public DateTime PlacedOn { get; init; } = DateTime.UtcNow;
}