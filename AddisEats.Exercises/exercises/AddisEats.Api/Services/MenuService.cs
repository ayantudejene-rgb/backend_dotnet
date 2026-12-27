using AddisEats.Api.Data;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class MenuService : IMenuService
{
    public IReadOnlyList<MenuItem> ForRestaurant(int restaurantId, string? category)
    {
        return InMemoryStore.MenuItems
            .Where(m => m.RestaurantId == restaurantId)
            .Where(m => category == null || m.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
            .OrderBy(m => m.Name)
            .ToList();
    }
}