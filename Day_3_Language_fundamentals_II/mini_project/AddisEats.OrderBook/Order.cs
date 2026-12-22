namespace AddisEats.OrderBook;

public class Order
{
    private readonly List<OrderLine> _lines = new();

    public string Customer { get; }
    public string Area { get; }
    public DateTime PlacedOn { get; }

    public Order(string customer, string area)
    {
        if (string.IsNullOrWhiteSpace(customer))
            throw new ArgumentException("Customer is required.", nameof(customer));
        if (string.IsNullOrWhiteSpace(area))
            throw new ArgumentException("Area is required.", nameof(area));

        Customer = customer;
        Area = area;
        PlacedOn = DateTime.UtcNow;
    }

    public IReadOnlyList<OrderLine> Lines => _lines;

    
    public decimal Total => _lines.Sum(l => l.Item.PriceEtb * l.Quantity);

    public void AddLine(MenuItem item, int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive.", nameof(quantity));
        if (item.PriceEtb <= 0m)
            throw new ArgumentException("Price must be positive.", nameof(item));

        _lines.Add(new OrderLine(item, quantity));
    }
}