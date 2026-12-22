namespace AddisEats.Ctalog;

public class Order
{
    public int Id { get; init; }
    public string CustomerName { get; init; } = "";
    public string Area { get; init; } = "";
    public decimal Subtotal { get; init; }
    public DateTime PlacedOn { get; init; }
}