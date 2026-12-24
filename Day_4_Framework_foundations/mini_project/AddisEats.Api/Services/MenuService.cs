using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class MenuService : IMenuService
{
    private static readonly List<MenuItem> _items = new()
    {
        new MenuItem(1, "Doro Wat", "Main", 320m),
        new MenuItem(2, "Tibs", "Main", 450m),
        new MenuItem(3, "Shiro", "Main", 180m),
        new MenuItem(4, "Injera", "Side", 30m),
        new MenuItem(5, "Buna", "Beverage", 25m),
        new MenuItem(6, "Kitfo", "Main", 520m)
    };

    private static int _nextId = 7;

    public IEnumerable<MenuItem> GetMenu(string? category, int page, int pageSize)
    {
        var query = _items.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(m => m.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

        return query
            .OrderBy(m => m.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();
    }

    public MenuItem? GetById(int id) => _items.FirstOrDefault(m => m.Id == id);

    public MenuItem Create(string name, string category, decimal priceEtb)
    {
        if (priceEtb <= 0m)
            throw new ArgumentException("Price must be positive.", nameof(priceEtb));

        var item = new MenuItem(_nextId++, name, category, priceEtb);
        _items.Add(item);
        return item;
    }
}