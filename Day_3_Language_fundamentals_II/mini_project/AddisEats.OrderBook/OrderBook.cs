namespace AddisEats.OrderBook;

public class OrderBook
{
    private readonly List<Order> _orders = new();
    private readonly List<MenuItem> _menu = new();

    public IReadOnlyList<Order> Orders => _orders;
    public IReadOnlyList<MenuItem> Menu => _menu;

    public void AddMenuItem(MenuItem item)
    {
        if (item.PriceEtb <= 0m)
            throw new ArgumentException("Price must be positive.", nameof(item));
        _menu.Add(item);
    }

    public MenuItem? FindMenuItem(int id) => _menu.FirstOrDefault(m => m.Id == id);

    public void PlaceOrder(Order order)
    {
        if (order.Lines.Count == 0)
            throw new ArgumentException("Order must have at least one line.", nameof(order));
        _orders.Add(order);
    }

    public IEnumerable<Order> OrdersForArea(string area) =>
        _orders
            .Where(o => o.Area == area)
            .OrderByDescending(o => o.Total)
            .ThenBy(o => o.Customer);

    public decimal TotalRevenue => _orders.Sum(o => o.Total);

    public string BusiestCategory()
    {
        var busiest = _orders
            .SelectMany(o => o.Lines)
            .GroupBy(l => l.Item.Category)
            .OrderByDescending(g => g.Sum(l => l.Quantity))
            .FirstOrDefault();

        return busiest?.Key ?? "None";
    }

    
    public IEnumerable<Order> Page(int pageNumber, int pageSize = 5)
    {
        if (pageNumber < 1)
            throw new ArgumentException("Page number must be at least 1.", nameof(pageNumber));
        if (pageSize < 1)
            throw new ArgumentException("Page size must be at least 1.", nameof(pageSize));

        return _orders
            .OrderByDescending(o => o.PlacedOn)
            .ThenBy(o => o.Customer)      
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize);
    }
}